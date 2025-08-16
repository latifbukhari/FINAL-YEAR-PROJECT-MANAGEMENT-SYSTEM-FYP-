using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using WebApplication13.Models;

namespace WebApplication13.Controllers
{
    public class AdminnController : Controller
    {
        private DbContext db = new DbContext();

        public JsonResult IsGroupNameAvailable(string groupName, int groupId)
        {
            bool isAvailable = !db.Groups.Any(g => g.GroupName == groupName && g.GroupId != groupId);
            return Json(isAvailable, JsonRequestBehavior.AllowGet);
        }


        public JsonResult IsGroupNameAvailable(string groupName)
{
    bool exists = db.Groups.Any(g => g.GroupName == groupName);
    return Json(!exists, JsonRequestBehavior.AllowGet); // true if available
}

        // GET: Adminn/EditJury/5
        // GET: Adminn/EditJury
        public ActionResult EditJury(int id)
        {
            var jury = db.juries.Find(id); // Fetch the jury from DB
            if (jury == null)
                return HttpNotFound();

            ViewBag.Jury = jury;
            ViewBag.Judges = db.Judges.ToList();

            return View();
        }

        // POST: Adminn/EditJury
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditJury(int JuryId, string juryName, int[] selectedJudges)
        {
            var jury = db.juries.Find(JuryId);
            if (jury == null)
                return HttpNotFound();

            if (selectedJudges == null || selectedJudges.Length != 3)
            {
                ViewBag.Error = "Please select exactly 3 judges.";
                ViewBag.Jury = jury;
                ViewBag.Judges = db.Judges.ToList();
                return View();
            }

            // Unassign any judge currently assigned to this jury but not selected now
            var currentlyAssigned = db.Judges.Where(j => j.JuryId == JuryId).ToList();
            foreach (var judge in currentlyAssigned)
            {
                if (!selectedJudges.Contains(judge.JudgeId))
                {
                    judge.JuryId = null; // Unassign from jury
                }
            }

            // Assign new judges
            foreach (var judgeId in selectedJudges)
            {
                var judge = db.Judges.Find(judgeId);
                if (judge == null)
                    continue;

                if (judge.JuryId != null && judge.JuryId != JuryId)
                {
                    ViewBag.Error = $"Judge {judge.Name} is already assigned to another jury.";
                    ViewBag.Jury = jury;
                    ViewBag.Judges = db.Judges.ToList();
                    return View();
                }

                judge.JuryId = JuryId;
            }

            // Update jury name (optional if editable)
            jury.JuryName = juryName;

            db.SaveChanges();

            return RedirectToAction("ManageJury"); // Redirect to jury list or dashboard
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult DeleteJudge(int id)
        {
            var judge = db.Judges.Find(id);
            if (judge == null)
                return Json(new { success = false, message = "Judge not found." });

            if (judge.JuryId != null)
                return Json(new { success = false, message = "Judge is part of a jury and cannot be deleted." });

            db.Judges.Remove(judge);
            db.SaveChanges();

            return Json(new { success = true });
        }




        // GET: Adminn/DeleteContact/5
        public ActionResult DeleteContact(int? id)
        {
            if (id == null) return HttpNotFound();

            var contact = db.Contacts.Find(id);
            if (contact == null) return HttpNotFound();

            return View(contact); // Loads DeleteContact.cshtml
        }

        // POST: Adminn/DeleteConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult DeleteContactConfirmed(int id)
        {
            var contact = db.Contacts.Find(id);
            if (contact != null)
            {
                db.Contacts.Remove(contact);
                db.SaveChanges();
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }





        public ActionResult EditStudent(int id)
        {
            var student = db.Students.FirstOrDefault(s => s.StudentId == id);
            if (student == null)
            {
                return HttpNotFound();
            }

            return View(student);
        }

        [HttpPost]
[ValidateAntiForgeryToken]
public ActionResult EditStudent(Student student)
{
    if (ModelState.IsValid)
    {
        // Fetch the existing student
        var existingStudent = db.Students.FirstOrDefault(s => s.StudentId == student.StudentId);
        if (existingStudent == null)
        {
            return HttpNotFound();
        }

        // Update only the Name field
        existingStudent.Name = student.Name;

        // Save changes
        db.SaveChanges();

        // Fixed message to refer to "Student"
        TempData["SuccessMessage"] = "Details updated successfully!";

        // Redirect to ManageStudent view
        return RedirectToAction("ManageStudent");
    }

    // If model is invalid, return the form with validation messages
    return View(student);
}


        // POST: Adminn/EditStudent/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult EditStudent(Student student)
        //{

        //    if (ModelState.IsValid)
        //    {
        //        var existingSupervisor = db.Students.FirstOrDefault(s => s.StudentId == student.StudentId);
        //        if (existingSupervisor == null)
        //        {
        //            return HttpNotFound();
        //        }

        //        existingSupervisor.Name = student.Name;

        //        db.SaveChanges();

        //        TempData["SuccessMessage"] = "Supervisor details updated successfully!";
        //        return RedirectToAction("ManageStudent"); // Redirect back to the list page
        //    }

        //    return View(student);
        //}


        // POST: Admin/DeleteStudent/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteStudent(int id)
        {
            using (var db = new DbContext())
            {
                var student = db.Students.Find(id);
                if (student == null)
                {
                    TempData["ErrorMessage"] = "Student not found.";
                    return RedirectToAction("ManageStudent");
                }

                db.Students.Remove(student);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Student deleted successfully!";
                return RedirectToAction("ManageStudent");
            }
        }


        public ActionResult Login()
        {
            return View();
        }

        // POST: Admin/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(Admin admin)
        {
            var adminFromDb = db.Admins
                .FirstOrDefault(a => a.Username == admin.Username && a.Password == admin.Password);

            if (adminFromDb != null)
            {
                Session["AdminId"] = adminFromDb.AdminId;
                Session["Username"] = adminFromDb.Username;
                Session["Role"] = adminFromDb.Role;

                return RedirectToAction("Dashboard");
            }
            else
            {
                ViewBag.ErrorMessage = "Invalid Username or Password.";
            }

            return View(admin);
        }


        // GET: Admin/Dashboard
        public ActionResult Dashboard()
        {
            if (Session["AdminId"] == null)
            {
                return RedirectToAction("Login");
            }

            // Display the admin dashboard
            return View();
        }

        // Admin actions to manage supervisors or groups
        public ActionResult ManageSupervisors()
        {
            var supervisors = db.Supervisors.ToList();
            return View(supervisors);
        }

        // Add new supervisor
        public ActionResult AddSupervisor()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddSupervisor(Supervisor supervisor)
        {
            // Server-side validation
            if (ModelState.IsValid)
            {
                bool isDuplicate = false;

                // Check Username
                if (db.Supervisors.Any(s => s.Username.ToLower() == supervisor.Username.ToLower()))
                {
                    ModelState.AddModelError("Username", "Username already exists.");
                    isDuplicate = true;
                }

                // Check Email
                if (db.Supervisors.Any(s => s.Email.ToLower() == supervisor.Email.ToLower()))
                {
                    ModelState.AddModelError("Email", "Email already exists.");
                    isDuplicate = true;
                }

                // Check WhatsApp Number
                if (db.Supervisors.Any(s => s.WhatsAppNumber == supervisor.WhatsAppNumber))
                {
                    ModelState.AddModelError("WhatsAppNumber", "WhatsApp number already exists.");
                    isDuplicate = true;
                }

                if (!isDuplicate)
                {
                    db.Supervisors.Add(supervisor);
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Supervisor created successfully!";
                    return RedirectToAction("ManageSupervisors");
                }
            }

            // If invalid model or duplicates found, return view with validation messages
            return View(supervisor);
        }
        // GET: Delete Group
        public ActionResult DeleteGroup(int id)
        {
            var group = db.Groups.FirstOrDefault(g => g.GroupId == id);
            if (group == null)
            {
                return HttpNotFound();
            }

            return View(group);
        }

        // POST: Confirm Delete Group
        [HttpPost, ActionName("DeleteGroup")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteGroupConfirmed(int id)
        {
            var group = db.Groups.FirstOrDefault(g => g.GroupId == id);
            if (group == null)
            {
                return HttpNotFound();
            }

            db.Groups.Remove(group);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Group deleted successfully!";
            return RedirectToAction("ManageGroups");
        }




        public ActionResult AssignGroupsToSupervisor()
        {
            var supervisors = db.Supervisors.ToList();
            var groups = db.Groups.ToList(); // Get list of groups
            ViewBag.Supervisors = new SelectList(supervisors, "SupervisorId", "Name"); // Dropdown for supervisors
            ViewBag.Groups = groups; // Pass the list of groups to the view

            return View();
        }


        [HttpPost]
        public ActionResult AssignGroupsToSupervisor(int supervisorId, List<int> groupIds)
        {

            if (supervisorId == 0 || groupIds == null || !groupIds.Any())
            {
                var supervisors = db.Supervisors.ToList();
                var groups = db.Groups.ToList();

                ViewBag.Supervisors = new SelectList(supervisors, "SupervisorId", "Name");
                ViewBag.Groups = groups;

                ViewBag.Message = "Please select a supervisor and at least one group.";
                return RedirectToAction("AssignGroupsToSupervisor");
            }

            var supervisor = db.Supervisors.Find(supervisorId);
            if (supervisor == null)
            {
                ViewBag.Message = "Supervisor not found.";
                return RedirectToAction("AssignGroupsToSupervisor");
            }

            // Fetch groups currently assigned to this supervisor
            var currentGroups = db.Groups.Where(g => g.SupervisorId == supervisorId).ToList();

            // Fetch groups to assign
            var groupsToAssign = db.Groups.Where(g => groupIds.Contains(g.GroupId)).ToList();

            // Remove groups no longer assigned
            foreach (var group in currentGroups)
            {
                if (!groupIds.Contains(group.GroupId))
                {
                    group.SupervisorId = null; // Or a default supervisor
                }
            }

            // Assign selected groups to the supervisor
            foreach (var group in groupsToAssign)
            {
                group.SupervisorId = supervisorId;
            }

            try
            {
                db.SaveChanges();
                ViewBag.Message = "Groups have been successfully assigned to the supervisor.";
            }
            catch (DbUpdateException ex)
            {
                var innerException = ex.InnerException?.InnerException;
                ViewBag.Error = "Error updating database: " + innerException?.Message;
            }

            return RedirectToAction("AssignGroupsToSupervisor");
        }

        // GET: CreateGroup
        public ActionResult CreateGroup()
        {
            ViewBag.ExistingGroupNames = db.Groups.Select(g => g.GroupName.ToLower()).ToList();

            ViewBag.Supervisors = new SelectList(db.Supervisors, "SupervisorId", "Name");

            // Load existing group names in lowercase
            ViewBag.ExistingGroupNames = db.Groups
                                          .Select(g => g.GroupName.ToLower())
                                          .ToList();

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateGroup(Group group)
        {
            if (group == null || string.IsNullOrWhiteSpace(group.GroupName))
            {
                ModelState.AddModelError("GroupName", "Group name is required.");
            }
            else
            {
                // Normalize group name for comparison
                var normalizedGroupName = group.GroupName.Trim().ToLower();

                // Check duplicates with normalized name
                bool isDuplicate = db.Groups.Any(g => g.GroupName.ToLower() == normalizedGroupName);

                if (isDuplicate)
                {
                    ModelState.AddModelError("GroupName", "This group name already exists. Please choose a different name.");
                }
            }

            if (ModelState.IsValid)
            {
                // Save trimmed and clean name
                group.GroupName = group.GroupName.Trim();

                db.Groups.Add(group);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Group created successfully!";
                return RedirectToAction("ManageGroups");
            }

            // If invalid, reload supervisors and existing group names
            ViewBag.Supervisors = new SelectList(db.Supervisors, "SupervisorId", "Name");
            ViewBag.ExistingGroupNames = db.Groups.Select(g => g.GroupName.ToLower()).ToList();

            return View(group);
        }




        public ActionResult ManageGroups()
        {
            var groups = db.Groups.Include("Supervisor").ToList();
            return View(groups);
        }
        public ActionResult ManageJury()
        {
            var juries = db.juries.Include("Judges").ToList(); // Assuming a Jury has Judges
            return View(juries);
        }
        public ActionResult ManageJudge()
        {
            var judge = db.Judges.Include("JudgeReviews").ToList(); // Assuming a Jury has Judges
            return View(judge);
        }
        public ActionResult ViewContact()
        {
            var contacts = db.Contacts.ToList(); // Fetch contacts from Contact table
            return View(contacts);
        }


        public ActionResult ViewAllProjects()
        {
            var projects = db.Projects.ToList(); // Fetch projects

            // Load related data for each project manually
            foreach (var project in projects)
            {
                var group = db.Groups.Find(project.GroupId); // Find the related group
                if (group != null)
                {
                    project.Group = group; // Assign the group
                    project.Group.Supervisor = db.Supervisors.Find(group.SupervisorId); // Assign supervisor
                }
            }

            return View(projects);
        }

        // Edit Action (GET)
        public ActionResult Edit(int id)
        {
            var supervisor = db.Supervisors.FirstOrDefault(s => s.SupervisorId == id);
            if (supervisor == null)
            {
                return HttpNotFound();
            }

            return View(supervisor);
        }

        // Edit Action (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Supervisor supervisor)
        {
            if (ModelState.IsValid)
            {
                var existingSupervisor = db.Supervisors.FirstOrDefault(s => s.SupervisorId == supervisor.SupervisorId);
                if (existingSupervisor == null)
                {
                    return HttpNotFound();
                }

                existingSupervisor.Name = supervisor.Name;
                existingSupervisor.Username = supervisor.Username;
                existingSupervisor.Email = supervisor.Email;
                existingSupervisor.Password = supervisor.Password;

                db.SaveChanges();

                TempData["SuccessMessage"] = "Details updated successfully!";
                return RedirectToAction("ManageSupervisors"); // Redirect back to the list page
            }

            return View(supervisor);
        }

        // Delete Action (GET)
        public ActionResult Delete(int id)
        {
            var supervisor = db.Supervisors.FirstOrDefault(s => s.SupervisorId == id);
            if (supervisor == null)
            {
                return HttpNotFound();
            }

            // Check if the supervisor is assigned to any group
            bool isAssigned = db.Groups.Any(g => g.SupervisorId == id);
            if (isAssigned)
            {
                TempData["ErrorMessage"] = "This supervisor is assigned to a group and cannot be deleted.";
                return RedirectToAction("ManageSupervisors"); // Redirect back to the list page
            }

            return View(supervisor);
        }

        // Delete Action (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var supervisor = db.Supervisors.FirstOrDefault(s => s.SupervisorId == id);
            if (supervisor == null)
            {
                return HttpNotFound();
            }

            // Check again before deleting (to handle concurrency)
            bool isAssigned = db.Groups.Any(g => g.SupervisorId == id);
            if (isAssigned)
            {
                TempData["ErrorMessage"] = "This supervisor is assigned to a group and cannot be deleted.";
                return RedirectToAction("ManageSupervisors");
            }

            db.Supervisors.Remove(supervisor);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Supervisor deleted successfully!";
            return RedirectToAction("ManageSupervisors");
        }

        // Edit Action (GET)
        public ActionResult EditG(int id)
        {
            var group = db.Groups.FirstOrDefault(g => g.GroupId == id);
            if (group == null)
            {
                return HttpNotFound();
            }

            // You can pass other data like the list of supervisors if needed for editing
            ViewBag.Supervisors = new SelectList(db.Supervisors, "SupervisorId", "Name", group.SupervisorId);
            return View(group);
        }

        // Edit Action (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditG(Group group)
        {
            if (ModelState.IsValid)
            {
                var existingGroup = db.Groups.FirstOrDefault(g => g.GroupId == group.GroupId);
                if (existingGroup == null)
                {
                    return HttpNotFound();
                }

                // Update group properties
                existingGroup.GroupName = group.GroupName;
                existingGroup.SupervisorId = group.SupervisorId;  // If you're assigning a supervisor

                db.SaveChanges();

                TempData["SuccessMessage"] = "Group details updated successfully!";
                return RedirectToAction("ManageGroups"); // Redirect back to the list page
            }

            // If validation fails, you can re-populate the dropdown for supervisors
            ViewBag.Supervisors = new SelectList(db.Supervisors, "SupervisorId", "Name", group.SupervisorId);
            return View(group);
        }

        public ActionResult CreateJudge()
        {
            var existingJudges = db.Judges
                .Select(j => new { j.Name, j.Email })
                .ToList();

            ViewBag.ExistingJudgesJson = new JavaScriptSerializer().Serialize(existingJudges);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateJudge(Judge model)
        {
            if (ModelState.IsValid)
            {
                string trimmedName = model.Name?.Trim().ToLower();
                string trimmedEmail = model.Email?.Trim().ToLower();

                bool isDuplicate = db.Judges.Any(j =>
                    j.Name.Trim().ToLower() == trimmedName ||
                    j.Email.Trim().ToLower() == trimmedEmail);

                if (isDuplicate)
                {
                    ViewBag.Error = "A judge with the same name or email already exists.";

                    // Pass existing judges again for JS side
                    var existingJudges = db.Judges
                        .Select(j => new { j.Name, j.Email })
                        .ToList();
                    ViewBag.ExistingJudgesJson = new JavaScriptSerializer().Serialize(existingJudges);

                    return View(model);
                }

                db.Judges.Add(model);
                db.SaveChanges();

                TempData["Message"] = "Judge created successfully!";
                return RedirectToAction("Dashboard");
            }

            // Refill ViewBag in case of model errors
            var judges = db.Judges
                .Select(j => new { j.Name, j.Email })
                .ToList();
            ViewBag.ExistingJudgesJson = new JavaScriptSerializer().Serialize(judges);

            return View(model);
        }




        // Create Jury
        public ActionResult CreateJury()
        {
            // Get the next jury name automatically
            int nextNumber = (db.juries.Any()) ? db.juries.Max(j => j.JuryId) + 1 : 1;
            ViewBag.NextJuryName = "Jury" + nextNumber;

            ViewBag.Judges = db.Judges.ToList(); // Get list of all available judges
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateJury(int[] selectedJudges)
        {
            if (selectedJudges == null || selectedJudges.Length != 3)
            {
                ViewBag.Error = "Exactly 3 judges must be selected.";
                ViewBag.Judges = db.Judges.ToList();

                int nextNumber = (db.juries.Any()) ? db.juries.Max(j => j.JuryId) + 1 : 1;
                ViewBag.NextJuryName = "Jury" + nextNumber;

                return View();
            }

            // Generate jury name automatically
            int juryNumber = (db.juries.Any()) ? db.juries.Max(j => j.JuryId) + 1 : 1;
            var jury = new Jury
            {
                JuryName = "Jury" + juryNumber
            };
            db.juries.Add(jury);
            db.SaveChanges();

            foreach (var judgeId in selectedJudges)
            {
                var judge = db.Judges.Find(judgeId);
                if (judge != null)
                {
                    judge.JuryId = jury.JuryId;
                }
            }

            db.SaveChanges();
            TempData["Message"] = "Jury created successfully!";
            return RedirectToAction("Dashboard");
        }


        [HttpGet]
        public ActionResult AssignGroupsToJury()
        {
            // Fetch all juries and groups that haven't been assigned yet
            ViewBag.Juries = db.juries.ToList();  // Fetch all juries
            ViewBag.Groups = db.Groups.Where(g => g.JuryId == null).ToList();  // Fetch groups that haven't been assigned to any jury

            return View();
        }

        [HttpPost]
        public ActionResult AssignGroupsToJury(int juryId, List<int> groupIds)
        {
            if (juryId > 0 && groupIds != null && groupIds.Any())
            {
                // Fetch the jury using the provided juryId
                var jury = db.juries.Find(juryId);
                if (jury != null)
                {
                    // Assign the selected groups to the jury
                    foreach (var groupId in groupIds)
                    {
                        var group = db.Groups.Find(groupId);
                        if (group != null)
                        {
                            group.JuryId = juryId;  // Assign the juryId to the group
                        }
                    }

                    // Save the changes to the database
                    db.SaveChanges();
                    TempData["Success"] = "Groups assigned to the jury successfully.";
                }
                else
                {
                    TempData["Error"] = "Selected jury does not exist.";
                }
            }
            else
            {
                TempData["Error"] = "Please select a valid jury and at least one group.";
            }

            // Redirect back to the same page to show the result
            return RedirectToAction("AssignGroupsToJury");
        }

        public ActionResult TotalProjects()
        {
            var projects = db.Projects.ToList();
            return View(projects);
        }

        // Show only projects submitted this year
        public ActionResult ThisYearProjects()
        {
            int currentYear = DateTime.Now.Year;
            var projects = db.Projects.Where(p => p.SubmissionDate.HasValue && p.SubmissionDate.Value.Year == currentYear).ToList();
            return View("TotalProjects", projects); // Reuse the same view
        }

        //student

        public ActionResult ManageStudent()
        {
            var students = db.Students.ToList();
            return View(students);
        }
        // GET: AddStudent
        public ActionResult AddStudent()
        {
            ViewBag.Groups = db.Groups.ToList();

            var groupCounts = db.Students
                                .GroupBy(s => s.GroupId)
                                .ToDictionary(g => g.Key, g => g.Count());

            ViewBag.GroupCounts = groupCounts;

            return View();
        }

        // POST: AddStudent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddStudent(Student student)
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(student);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Student added successfully!";
                return RedirectToAction("ManageStudent");
            }

            ViewBag.Groups = new SelectList(db.Groups.ToList(), "GroupId", "GroupId");
            return View(student);
        }
        // GET: Adminn/EditGroup/5
        public ActionResult EditGroup(int id)
        {
            var group = db.Groups.Find(id);
            if (group == null)
            {
                return HttpNotFound();
            }
            return View(group);
        }

        // POST: Adminn/EditGroup/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditGroup(Group model)
        {
            if (ModelState.IsValid)
            {
                var groupInDb = db.Groups.Find(model.GroupId);
                if (groupInDb == null)
                {
                    return HttpNotFound();
                }

                // Check if another group has the same GroupName (excluding current group)
                bool groupNameExists = db.Groups.Any(g => g.GroupName == model.GroupName && g.GroupId != model.GroupId);

                if (groupNameExists)
                {
                    ModelState.AddModelError("GroupName", "This group name is already taken.");
                    return View(model);
                }

                // Update if no duplicate found
                groupInDb.GroupName = model.GroupName;
                groupInDb.Password = model.Password;
                groupInDb.IsTerminated = model.IsTerminated;  // Save the status field

                db.SaveChanges();

                TempData["ToastMessage"] = "Group updated successfully!";
                return RedirectToAction("ManageGroups");
            }

            return View(model);
        }






        // Add Student (GET)
        //public ActionResult AddStudent()
        //{
        //    ViewBag.Groups = db.Groups.ToList();
        //    return View();
        //}

        //// Add Student (POST)
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult AddStudent(Student student)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        db.Students.Add(student);
        //        db.SaveChanges();
        //        return RedirectToAction("ManageStudents");
        //    }
        //    ViewBag.Groups = db.Groups.ToList();
        //    return View(student);
        //}

        // Edit Student (GET)

    }
}
