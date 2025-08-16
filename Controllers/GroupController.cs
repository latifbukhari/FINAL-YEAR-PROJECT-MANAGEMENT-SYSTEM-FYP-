using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebApplication13.Models;
using System.Threading.Tasks;


namespace WebApplication13.Controllers
{
    public class GroupController : Controller
    {
        private DbContext db = new DbContext();

        public ActionResult JuryMembers(string groupName)
        {
            if (string.IsNullOrEmpty(groupName))
                return HttpNotFound();

            var group = db.Groups
                          .Include("Supervisor")
                          .Include("Jury.Judges")
                          .FirstOrDefault(g => g.GroupName == groupName);

            if (group == null)
                return HttpNotFound();

            // Defensive null assignments:
            if (group.Jury == null)
            {
                group.Jury = new Jury
                {
                    JuryName = "No Jury Assigned",
                    Judges = new List<Judge>()
                };
            }
            else if (group.Jury.Judges == null)
            {
                group.Jury.Judges = new List<Judge>();
            }

            if (group.Supervisor == null)
            {
                group.Supervisor = new Supervisor
                {
                    Name = "No supervisor assigned"
                };
            }

            return View(group);
        }







        public ActionResult Dashboard()
        {
            if (Session["GroupId"] == null)
                return RedirectToAction("GroupLogin");

            int groupId = Convert.ToInt32(Session["GroupId"]);

            var group = db.Groups.FirstOrDefault(g => g.GroupId == groupId);
            if (group == null)
                return HttpNotFound();

            if (group.IsTerminated)
            {
                Session.Clear();
                TempData["Message"] = "This group has been terminated and cannot access the dashboard.";
                return RedirectToAction("GroupLogin");
            }

            var supervisor = db.Supervisors.FirstOrDefault(s => s.SupervisorId == group.SupervisorId);

            // Check if the group has submitted a proposal to jury
            var proposal = db.Proposals.FirstOrDefault(p => p.GroupId == groupId);

            bool isSubmittedToJury = proposal != null;                     // Proposal exists means submitted
            bool isJuryApproved = proposal != null && proposal.Status == "Approved"; // Jury approved status

            ViewBag.IsSubmittedToJury = isSubmittedToJury;
            ViewBag.IsJuryApproved = isJuryApproved;

            ViewBag.SupervisorWhatsAppNumber = supervisor?.WhatsAppNumber;

            return View();
        }




        ////public ActionResult Dashboard()
        ////{
        ////    // Check if the user is logged in (GroupId exists in the session)
        ////    if (Session["GroupId"] == null)
        ////        return RedirectToAction("GroupLogin");

        ////    // Get the current GroupId from the session
        ////    int groupId = Convert.ToInt32(Session["GroupId"]);

        ////    // Check if a project submission exists for this group
        ////    bool isSubmissionDone = db.Projects.Any(p => p.GroupId == groupId && p.SubmissionFilePath != null);
        ////    // Pass the submission status to the view
        ////    ViewBag.IsSubmissionDone = isSubmissionDone;

        ////    return View();
        ////}

        //public ActionResult Dashboard()
        //{
        //    if (Session["GroupId"] == null)
        //        return RedirectToAction("GroupLogin");

        //    return View();
        //}

        public ActionResult GroupLogin()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GroupLogin(string groupName, string password)
        {
            // Find the group by name and password
            var group = db.Groups.Include("Students")
                                 .FirstOrDefault(g => g.GroupName == groupName && g.Password == password);

            if (group == null)
            {
                ViewBag.Message = "Invalid group name or password.";
                return View();
            }

            // Check if group is terminated
            if (group.IsTerminated)
            {
                ViewBag.Message = "This group has been terminated and cannot log in.";
                return View();
            }

            // Count students in group
            int studentCount = group.Students.Count();

            if (studentCount < 3)
            {
                ViewBag.Message = "This group must have at least 3 students to log in.";
                return View();
            }

            if (studentCount > 4)
            {
                ViewBag.Message = "This group cannot have more than 4 students.";
                return View();
            }

            // Successful login
            Session["GroupId"] = group.GroupId;
            Session["GroupName"] = group.GroupName;

            return RedirectToAction("Dashboard", "Group");
        }


        //public ActionResult GroupLogin(string groupName, string password)
        //{
        //    var group = db.Groups.FirstOrDefault(g => g.GroupName == groupName && g.Password == password);
        //    if (group != null)
        //    {
        //        Session["GroupId"] = group.GroupId;
        //        return RedirectToAction("Dashboard");
        //    }
        //    ViewBag.Error = "Invalid group name or password.";
        //    return View();
        //}


        //public ActionResult GroupLogin()
        //{
        //    return View();
        //}

        //[HttpPost]
        //public ActionResult GroupLogin(string groupName)
        //{
        //    var group = db.Groups.FirstOrDefault(g => g.GroupName == groupName);
        //    if (group != null)
        //    {
        //        Session["GroupId"] = group.GroupId;
        //        return RedirectToAction("Dashboard");
        //    }
        //    ViewBag.Error = "Group not found.";
        //    return View();
        //}

        // Group Attendance Page
        [HttpGet]
        public ActionResult GroupAttendance()
        {
            if (Session["GroupId"] == null) return RedirectToAction("GroupLogin");

            var groupId = (int)Session["GroupId"];
            var attendanceRecords = db.Attendances
                .Where(a => a.GroupId == groupId)
                .OrderByDescending(a => a.Date)
                .ToList();

            return View(attendanceRecords);
        }

        public ActionResult Tasks()
        {
            if (Session["GroupId"] == null)
                return RedirectToAction("GroupLogin");

            int groupId = (int)Session["GroupId"];
            var tasks = db.Tasks.Where(t => t.GroupId == groupId).ToList();
            return View(tasks);
        }
        public ActionResult SubmitTask(int taskId)
        {
            var task = db.Tasks.FirstOrDefault(t => t.TaskID == taskId);
            if (task == null)
            {
                return HttpNotFound("Task not found.");
            }
            return View(task); // Pass the task to the view
        }

        //public ActionResult SubmitTask()
        //{
        //    var task = db.Tasks.FirstOrDefault();
        //    // Here, you can return the view to display the task submission form
        //    return View();
        //}

        // POST: Home/SubmitTask

        public ActionResult CreateProject()
        {
            // Assuming the GroupId of the logged-in user is stored in Session
            var groupId = Session["GroupId"] != null ? (int)Session["GroupId"] : 0;

            // Fetch the group from the database based on the logged-in user's group
            var group = db.Groups.FirstOrDefault(g => g.GroupId == groupId);

            if (group == null)
            {
                // No group found, pass an empty list to the dropdown
                ViewBag.Groups = new SelectList(new List<Group>(), "GroupId", "GroupName");
                ViewBag.Message = "No group found.";
            }
            else
            {
                // Only pass the logged-in user's group to the dropdown
                ViewBag.Groups = new SelectList(new List<Group> { group }, "GroupId", "GroupName");
            }

            return View();
        }

        [HttpPost]
        public ActionResult CreateProject(Project project, HttpPostedFileBase file)
        {
            try
            {
                // Ensure GroupId is valid
                if (project.GroupId <= 0)
                {
                    throw new InvalidOperationException("GroupID is required.");
                }

                // Fetch the group from the database
                var group = db.Groups.FirstOrDefault(g => g.GroupId == project.GroupId);
                if (group == null)
                {
                    throw new InvalidOperationException($"GroupID {project.GroupId} does not exist.");
                }

                // Check if the group has already submitted a project
                bool hasProject = db.Projects.Any(p => p.GroupId == project.GroupId);
                if (hasProject)
                {
                    ViewBag.Message = "You have already submitted a project.";
                    // Repopulate ViewBag.Groups to keep the dropdown visible
                    ViewBag.Groups = new SelectList(db.Groups, "GroupId", "GroupName");
                    return View();
                }

                // File upload logic
                if (file != null && file.ContentLength > 0)
                {
                    string folderPath = Server.MapPath("~/ProjectSubmissions");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string filePath = Path.Combine(folderPath, Path.GetFileName(file.FileName));
                    file.SaveAs(filePath);

                    // Set the project details
                    project.SubmissionFilePath = "/ProjectSubmissions/" + Path.GetFileName(file.FileName);
                    project.SubmissionDate = DateTime.Now;

                    // Add project to the database
                    db.Projects.Add(project);
                    db.SaveChanges();
                }
                else
                {
                    throw new InvalidOperationException("No file uploaded.");
                }

                return RedirectToAction("ViewProjects");
            }
            catch (Exception ex)
            {
                // Log or handle the exception
                Console.WriteLine("Exception: " + ex.Message);

                // Repopulate ViewBag.Groups if an error occurs
                ViewBag.Groups = new SelectList(db.Groups, "GroupId", "GroupName");
                ViewBag.Message = ex.Message;
                return View();
            }
        }


        // View group's projects
        public ActionResult ViewProjects()
        {
            int groupId = (int)Session["GroupId"];
            var projects = db.Projects.Where(p => p.GroupId == groupId).ToList();
            return View(projects);
        }
        [HttpPost]

        //[HttpPost]

        public ActionResult Dashboard(string groupName)
        {
            // Fetch the group based on the group name
            var group = db.Groups.Include("Tasks").FirstOrDefault(g => g.GroupName == groupName);

            if (group == null)
            {
                return HttpNotFound("Group not found.");
            }

            // Assuming you want to display the first task assigned to this group
            var task = group.Tasks.FirstOrDefault();

            if (task == null)
            {
                return HttpNotFound("No task found for this group.");
            }

            // Pass the task to the view
            return View(task);
        }

        [HttpPost]
        public ActionResult SubmitTask(int taskId, HttpPostedFileBase file)
        {
            // Find the task in the database
            var task = db.Tasks.Find(taskId);
            if (task == null)
            {
                return HttpNotFound("Task not found.");
            }

            // Process the file upload
            if (file != null && file.ContentLength > 0)
            {
                string folderPath = Server.MapPath("~/Submissions");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string uniqueFileName = Path.GetFileNameWithoutExtension(file.FileName) + "_" + Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                string path = Path.Combine(folderPath, uniqueFileName);

                try
                {
                    file.SaveAs(path);
                    task.SubmittedFilePath = "/Submissions/" + uniqueFileName;
                    task.SubmissionDate = DateTime.Now;
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.InternalServerError, "Error saving file: " + ex.Message);
                }
            }

            return RedirectToAction("Dashboard", new { groupName = task.Group.GroupName });
        }


        //public ActionResult SubmitTask(int? taskId, HttpPostedFileBase file)
        //{
        //    // Validate taskId
        //    if (taskId == null)
        //    {
        //        return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Task ID is required.");
        //    }

        //    // Find the task in the database
        //    var task = db.Tasks.Find(taskId);
        //    if (task == null)
        //    {
        //        return HttpNotFound("Task not found.");
        //    }

        //    // If a file was submitted, process the file
        //    if (file != null && file.ContentLength > 0)
        //    {
        //        string folderPath = Server.MapPath("~/Submissions");

        //        // Create directory if it doesn't exist
        //        if (!Directory.Exists(folderPath))
        //        {
        //            Directory.CreateDirectory(folderPath);
        //        }

        //        // Generate a unique file name
        //        string uniqueFileName = Path.GetFileNameWithoutExtension(file.FileName) + "_" + Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
        //        string path = Path.Combine(folderPath, uniqueFileName);

        //        try
        //        {
        //            // Save the file
        //            file.SaveAs(path);
        //            task.SubmittedFilePath = "/Submissions/" + uniqueFileName;
        //            task.SubmissionDate = DateTime.Now;

        //            // Save the changes to the database
        //            db.SaveChanges();
        //        }
        //        catch (Exception ex)
        //        {
        //            // Return an error message if something goes wrong
        //            return new HttpStatusCodeResult(HttpStatusCode.InternalServerError, "Error saving file: " + ex.Message);
        //        }
        //    }

        //    // Redirect to tasks list
        //    return RedirectToAction("Tasks");
        //}


        // GET: Group
        //public ActionResult Index()
        //{
        //    return View();
        //}

        //
        [HttpGet]
        public ActionResult SubmitProposal()
        {
            if (Session["GroupId"] == null)
                return RedirectToAction("GroupLogin");

            return View();
        }

        [HttpPost]
        public async Task<ActionResult> SubmitProposal(List<Proposal> proposals, List<HttpPostedFileBase> proposalFiles)
        {
            int groupId = Convert.ToInt32(Session["GroupId"]);
            var group = db.Groups.Find(groupId);

            if (group == null)
            {
                TempData["Error"] = "Group not found. Please log in again.";
                return RedirectToAction("GroupLogin");
            }

            if (group.JuryId == null)
            {
                TempData["Error"] = "Your group has not been assigned to a jury yet!";
                return RedirectToAction("SubmitProposal");
            }

            // 🛑 Check if group already submitted proposals
            var existingProposals = db.Proposals.Where(p => p.GroupId == groupId).ToList();
            if (existingProposals.Any())
            {
                TempData["Error"] = "You have already submitted proposals. Submission not allowed again.";
                return RedirectToAction("SubmitProposal");
            }

            if (proposals == null || proposals.Count != 3 || proposalFiles == null || proposalFiles.Count != 3)
            {
                TempData["Error"] = "You must submit exactly 3 proposals with 3 files!";
                return RedirectToAction("SubmitProposal");
            }

            for (int i = 0; i < 3; i++)
            {
                var proposal = proposals[i];
                var file = proposalFiles[i];

                if (file != null && file.ContentLength > 0)
                {
                    var uploadsFolder = Server.MapPath("~/Uploads/Proposals/");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    file.SaveAs(filePath);

                    proposal.FilePath = "/Uploads/Proposals/" + uniqueFileName;
                }
                else
                {
                    TempData["Error"] = "All proposals must have an uploaded file!";
                    return RedirectToAction("SubmitProposal");
                }

                proposal.GroupId = groupId;
                proposal.JuryId = group.JuryId.Value;
                proposal.Status = "Pending";

                db.Proposals.Add(proposal);
            }

            await db.SaveChangesAsync();

            TempData["Success"] = "Proposals and files submitted successfully.";
            return RedirectToAction("SubmitProposal");
        }

        //public async Task<ActionResult> SubmitProposal(List<Proposal> proposals, List<HttpPostedFileBase> proposalFiles)
        //{
        //    int groupId = Convert.ToInt32(Session["GroupId"]);
        //    var group = db.Groups.Find(groupId);

        //    if (group == null)
        //    {
        //        TempData["Error"] = "Group not found. Please log in again.";
        //        return RedirectToAction("GroupLogin");
        //    }

        //    if (group.JuryId == null)
        //    {
        //        TempData["Error"] = "Your group has not been assigned to a jury yet!";
        //        return RedirectToAction("SubmitProposal");
        //    }

        //    if (proposals == null || proposals.Count != 3 || proposalFiles == null || proposalFiles.Count != 3)
        //    {
        //        TempData["Error"] = "You must submit exactly 3 proposals with 3 files!";
        //        return RedirectToAction("SubmitProposal");
        //    }

        //    for (int i = 0; i < 3; i++)
        //    {
        //        var proposal = proposals[i];
        //        var file = proposalFiles[i];

        //        if (file != null && file.ContentLength > 0)
        //        {
        //            var uploadsFolder = Server.MapPath("~/Uploads/Proposals/");
        //            if (!Directory.Exists(uploadsFolder))
        //                Directory.CreateDirectory(uploadsFolder);

        //            var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
        //            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        //            file.SaveAs(filePath);

        //            proposal.FilePath = "/Uploads/Proposals/" + uniqueFileName;
        //        }
        //        else
        //        {
        //            TempData["Error"] = "All proposals must have an uploaded file!";
        //            return RedirectToAction("SubmitProposal");
        //        }

        //        proposal.GroupId = groupId;
        //        proposal.JuryId = group.JuryId.Value;
        //        proposal.Status = "Pending";

        //        db.Proposals.Add(proposal);
        //    }

        //    await db.SaveChangesAsync();

        //    TempData["Success"] = "Proposals and files submitted successfully.";
        //    return RedirectToAction("SubmitProposal");
        //}


        //public ActionResult SubmitProposal()
        //{
        //    if (Session["GroupId"] == null)
        //        return RedirectToAction("GroupLogin");

        //    return View();
        //}

        //[HttpPost]
        //public ActionResult SubmitProposal(List<Proposal> proposals)
        //{
        //    int groupId = Convert.ToInt32(Session["GroupId"]);
        //    var group = db.Groups.Find(groupId);

        //    if (group == null)
        //    {
        //        TempData["Error"] = "Group not found. Please log in again.";
        //        return RedirectToAction("Login", "Group");
        //    }

        //    if (group.JuryId == null)
        //    {
        //        TempData["Error"] = "Your group has not been assigned to a jury yet!";
        //        return RedirectToAction("SubmitProposal");
        //    }

        //    if (proposals == null || proposals.Count != 3)
        //    {
        //        TempData["Error"] = "You must submit exactly 3 proposals!";
        //        return RedirectToAction("SubmitProposal");
        //    }

        //    foreach (var proposal in proposals)
        //    {
        //        proposal.GroupId = groupId;
        //        proposal.JuryId = group.JuryId.Value; // Convert nullable int to int
        //        proposal.Status = "Pending";
        //        db.Proposals.Add(proposal);
        //    }

        //    db.SaveChanges();
        //    TempData["Success"] = "Proposals submitted successfully.";
        //    return RedirectToAction("SubmitProposal");
        //}
        public ActionResult ViewProposalStatus()
        {
            if (Session["GroupId"] == null)
                return RedirectToAction("GroupLogin");

            int groupId = Convert.ToInt32(Session["GroupId"]);

            // Fetch ALL proposals submitted by the group
            var proposals = db.Proposals
                .Where(p => p.GroupId == groupId)
                .OrderByDescending(p => p.ProposalId)
                .ToList();

            if (proposals == null || proposals.Count == 0)
            {
                TempData["ErrorMessage"] = "No proposals found for your group.";
                return RedirectToAction("Dashboard");
            }

            return View(proposals); // return list instead of single proposal
        }

        //public ActionResult ViewProposalStatus()
        //{
        //    if (Session["GroupId"] == null)
        //        return RedirectToAction("GroupLogin");

        //    int groupId = Convert.ToInt32(Session["GroupId"]);

        //    // Fetch the latest proposal submitted by the group
        //    var proposal = db.Proposals
        //        .Where(p => p.GroupId == groupId)
        //        .OrderByDescending(p => p.ProposalId) // Assuming latest proposal is the one with the highest ID
        //        .FirstOrDefault();

        //    if (proposal == null)
        //    {
        //        TempData["ErrorMessage"] = "No proposal found for your group.";
        //        return RedirectToAction("Dashboard"); // Redirect to group dashboard or another page
        //    }

        //    return View(proposal);
        //}


        public ActionResult ApprovedProposals()
        {
            if (Session["GroupId"] == null)
                return RedirectToAction("GroupLogin");

            int groupId = Convert.ToInt32(Session["GroupId"]);

            var approvedProposals = db.Proposals
                .Where(p => p.Status == "Approved" && p.GroupId == groupId)
                .Select(p => new ProposalViewModel
                {
                    ProposalId = p.ProposalId,
                    ProposalTitle = p.ProposalTitle,
                    ProposalDescription = p.ProposalDescription,
                    JuryId = p.JuryId,  // Ensure Jury is included
                    GroupId = p.GroupId
                })
                .ToList();

            return View(approvedProposals);
        }



    }
}