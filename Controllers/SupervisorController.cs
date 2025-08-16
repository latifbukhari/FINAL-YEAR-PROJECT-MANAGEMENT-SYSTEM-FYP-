using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication13.Models;

namespace WebApplication13.Controllers
{
    public class SupervisorController : Controller
    {
        private DbContext db = new DbContext();

        // Supervisor Login
        //[HttpGet]
        public ActionResult SupervisorLogin()
        {
            return View();
        }

        [HttpPost]
        public ActionResult SupervisorLogin(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.ErrorMessage = "Username and password are required.";
                return View();
            }

            var supervisor = db.Supervisors.FirstOrDefault(s => s.Username == username && s.Password == password);
            if (supervisor != null)
            {
                Session["SupervisorId"] = supervisor.SupervisorId;
                return RedirectToAction("Dashboard");
            }

            ViewBag.ErrorMessage = "Invalid username or password.";
            return View();
        }




        public ActionResult Dashboard()
        {
            if (Session["SupervisorId"] == null)
                return RedirectToAction("SupervisorLogin");

            return View();
        }

        // GET: SupervisorAttendance
        //public ActionResult SupervisorAttendance()
        //{
        //    if (Session["SupervisorId"] == null)
        //        return RedirectToAction("SupervisorLogin");

        //    int supervisorId = (int)Session["SupervisorId"];

        //    var groups = db.Supervisors
        //                   .Where(s => s.SupervisorId == supervisorId)
        //                   .SelectMany(s => s.Groups)
        //                   .ToList();

        //    ViewBag.SupervisorId = supervisorId;
        //    return View(groups);
        //}
        //[HttpPost]
        //public ActionResult SupervisorAttendance(List<AttendanceInputModel> attendanceList)
        //{
        //    if (attendanceList == null || !attendanceList.Any())
        //    {
        //        ViewBag.Message = "No attendance data received.";
        //        return View();
        //    }

        //    var supervisorId = (int)Session["SupervisorId"]; // Assuming supervisor ID is stored in session.

        //    foreach (var item in attendanceList)
        //    {
        //        // Check if attendance has already been marked for the group by the supervisor within the last 24 hours
        //        var lastMarkedAttendance = db.Attendances
        //            .Where(a => a.SupervisorId == supervisorId && a.GroupId == item.GroupId)
        //            .OrderByDescending(a => a.Date)
        //            .FirstOrDefault();

        //        if (lastMarkedAttendance != null && (DateTime.Now - lastMarkedAttendance.Date).TotalHours < 24)
        //        {
        //            // If attendance was marked within the last 24 hours, skip marking it again
        //            ViewBag.Message = "Attendance can only be marked once every 24 hours for each group.";
        //            return View();
        //        }

        //        // Save the attendance if it's allowed (no attendance marked in the last 24 hours)
        //        var attendance = new Attendance
        //        {
        //            GroupId = item.GroupId,
        //            SupervisorId = supervisorId,
        //            Date = DateTime.Now, // Mark the current date and time
        //            Status = item.Status // true for present, false for absent
        //        };

        //        db.Attendances.Add(attendance);
        //    }

        //    db.SaveChanges();

        //    ViewBag.Message = "Attendance marked successfully!";
        //    return View();
        //}
        public ActionResult SupervisorAttendance()
        {
            // Check if the supervisor is logged in.
            if (Session["SupervisorId"] == null)
            {
                return RedirectToAction("SupervisorLogin");
            }

            int supervisorId = (int)Session["SupervisorId"];

            // Get the groups assigned to the supervisor.
            var groups = db.Supervisors
                           .Where(s => s.SupervisorId == supervisorId)
                           .SelectMany(s => s.Groups)
                           .ToList();

            ViewBag.SupervisorId = supervisorId;
            return View(groups);
        }
        [HttpPost]
        public ActionResult SupervisorAttendance(List<AttendanceInputModel> attendanceList)
        {
            if (Session["SupervisorId"] == null)
                return RedirectToAction("SupervisorLogin");

            int supervisorId = (int)Session["SupervisorId"];
            ViewBag.SupervisorId = supervisorId;

            if (attendanceList == null || !attendanceList.Any())
            {
                ViewBag.Message = "No attendance data received.";
                // Reload groups to send back to the view
                var groupsForView = db.Supervisors
                                      .Where(s => s.SupervisorId == supervisorId)
                                      .SelectMany(s => s.Groups)
                                      .ToList();
                return View(groupsForView);
            }

            foreach (var item in attendanceList)
            {
                var lastMarked = db.Attendances
                    .Where(a => a.SupervisorId == supervisorId && a.GroupId == item.GroupId)
                    .OrderByDescending(a => a.Date)
                    .FirstOrDefault();

                if (lastMarked != null && (DateTime.Now - lastMarked.Date).TotalHours < 24)
                {
                    ViewBag.Message = "Attendance can only be marked once every 24 hours for each group.";
                    var groupsForView = db.Supervisors
                                          .Where(s => s.SupervisorId == supervisorId)
                                          .SelectMany(s => s.Groups)
                                          .ToList();
                    return View(groupsForView);
                }

                db.Attendances.Add(new Attendance
                {
                    GroupId = item.GroupId,
                    SupervisorId = supervisorId,
                    Date = DateTime.Now,
                    Status = item.Status
                });
            }

            db.SaveChanges();

            ViewBag.Message = "Attendance marked successfully!";

            // Return updated group list to re-render the form
            var updatedGroups = db.Supervisors
                                  .Where(s => s.SupervisorId == supervisorId)
                                  .SelectMany(s => s.Groups)
                                  .ToList();
            return View(updatedGroups);
        }

        public ActionResult AssignTask()
        {
            if (Session["SupervisorId"] == null)
                return RedirectToAction("SupervisorLogin");

            int supervisorId = (int)Session["SupervisorId"];

            // Fetch only active groups assigned to the supervisor
            var groups = db.Groups
                            .Where(g => g.SupervisorId == supervisorId && !g.IsTerminated) // Exclude terminated groups
                            .ToList();

            ViewBag.Groups = new SelectList(groups, "GroupID", "GroupName");
            return View();
        }

        // POST: Assign Task
        [HttpPost]
        public ActionResult AssignTask(Task task, HttpPostedFileBase file)
        {
            if (Session["SupervisorId"] == null)
                return RedirectToAction("SupervisorLogin");

            const int maxFileSize = 50 * 1024 * 1024; // 50 MB

            // Check if the selected group is terminated
            var group = db.Groups.FirstOrDefault(g => g.GroupId == task.GroupId);
            if (group == null || group.IsTerminated)
            {
                ModelState.AddModelError("GroupId", "The selected group is terminated and cannot receive tasks.");

                // Re-populate groups list (only active ones)
                int supervisorId = (int)Session["SupervisorId"];
                var activeGroups = db.Groups
                                     .Where(g => g.SupervisorId == supervisorId && !g.IsTerminated)
                                     .ToList();
                ViewBag.Groups = new SelectList(activeGroups, "GroupID", "GroupName");

                return View(task);
            }

            if (file != null && file.ContentLength > maxFileSize)
            {
                ModelState.AddModelError("File", "The file size exceeds the maximum allowed limit of 50 MB.");
                return View(task);
            }

            if (file != null && file.ContentLength > 0)
            {
                try
                {
                    // Save the file
                    string uploadsPath = Server.MapPath("~/Uploads");
                    if (!Directory.Exists(uploadsPath))
                    {
                        Directory.CreateDirectory(uploadsPath);
                    }

                    string filePath = Path.Combine(uploadsPath, Path.GetFileName(file.FileName));
                    file.SaveAs(filePath);

                    task.FilePath = "/Uploads/" + Path.GetFileName(file.FileName);

                    db.Tasks.Add(task);
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Task assigned successfully!";
                    return RedirectToAction("AssignTask");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"An error occurred while saving the file: {ex.Message}");
                    return View(task);
                }
            }

            ModelState.AddModelError("File", "Please upload a valid file.");
            return View(task);
        }


        //[HttpPost]
        //public ActionResult SupervisorAttendance(List<AttendanceInputModel> attendanceList)
        //{
        //    // Validate the attendance list received from the view.
        //    if (attendanceList == null || !attendanceList.Any())
        //    {
        //        ViewBag.Message = "No attendance data received.";
        //        return View();
        //    }

        //    int supervisorId = (int)Session["SupervisorId"]; // Get the supervisor's ID from the session.

        //    // Check if the supervisor has already marked attendance in the last 24 hours
        //    var lastMarkedAttendance = db.Attendances
        //        .Where(a => a.SupervisorId == supervisorId && a.Date.Date == DateTime.Today)
        //        .ToList();

        //    if (lastMarkedAttendance.Any())
        //    {
        //        // If any attendance has been marked today, prevent further attendance marking
        //        ViewBag.Message = "You have already marked attendance today. Please wait 24 hours to mark again.";
        //        return View();
        //    }

        //    // Proceed to save the attendance if it's within the 24-hour window
        //    foreach (var item in attendanceList)
        //    {
        //        // Save the attendance if it’s allowed (i.e., no attendance marked in the last 24 hours for this supervisor)
        //        var attendance = new Attendance
        //        {
        //            GroupId = item.GroupId,
        //            SupervisorId = supervisorId,
        //            Date = DateTime.Now, // Mark the current date and time
        //            Status = item.Status // true for present, false for absent
        //        };

        //        db.Attendances.Add(attendance);
        //    }

        //    // Save all changes to the database
        //    db.SaveChanges();

        //    // Show success message after attendance is saved
        //    ViewBag.Message = "Attendance marked successfully!";
        //    return View();
        //}



        //[HttpPost]
        //public ActionResult SupervisorAttendance(int groupId, bool status)
        //{
        //    if (Session["SupervisorId"] == null)
        //        return RedirectToAction("SupervisorLogin");

        //    int supervisorId = (int)Session["SupervisorId"];

        //    // Get group IDs assigned to the supervisor
        //    var assignedGroupIds = db.Supervisors
        //                             .Where(s => s.SupervisorId == supervisorId)
        //                             .SelectMany(s => s.Groups)
        //                             .Select(g => g.GroupId)
        //                             .ToList();

        //    if (!assignedGroupIds.Contains(groupId))
        //    {
        //        ViewBag.Message = "You are not assigned to this group.";
        //        ViewBag.Groups = db.Groups.Where(g => assignedGroupIds.Contains(g.GroupId)).ToList();
        //        return View();
        //    }

        //    // Get the latest attendance entry for this group and supervisor
        //    var lastAttendance = db.Attendances
        //                           .Where(a => a.GroupId == groupId && a.SupervisorId == supervisorId)
        //                           .OrderByDescending(a => a.Date)
        //                           .FirstOrDefault();

        //    if (lastAttendance != null && lastAttendance.Date.Date == DateTime.Today)
        //    {
        //        ViewBag.Message = "Attendance has already been marked today for this group.";
        //        ViewBag.Groups = db.Groups.Where(g => assignedGroupIds.Contains(g.GroupId)).ToList();
        //        return View();
        //    }

        //    // Save new attendance
        //    var attendance = new Attendance
        //    {
        //        GroupId = groupId,
        //        SupervisorId = supervisorId,
        //        Date = DateTime.Now,
        //        Status = status
        //    };

        //    db.Attendances.Add(attendance);
        //    db.SaveChanges();

        //    ViewBag.Message = "Attendance marked successfully!";
        //    ViewBag.Groups = db.Groups.Where(g => assignedGroupIds.Contains(g.GroupId)).ToList();

        //    return View();
        //}


        // POST: SupervisorAttendance
        //[HttpPost]
        //public ActionResult SupervisorAttendance(List<AttendanceInputModel> attendanceList)
        //{
        //    if (Session["SupervisorId"] == null)
        //        return RedirectToAction("SupervisorLogin");

        //    int supervisorId = (int)Session["SupervisorId"];
        //    DateTime today = DateTime.Today;

        //    foreach (var item in attendanceList)
        //    {
        //        // Skip if already marked for today
        //        bool alreadyMarked = db.Attendances.Any(a =>
        //            a.GroupId == item.GroupId &&
        //            a.SupervisorId == supervisorId &&
        //            a.Date == today
        //        );

        //        if (!alreadyMarked)
        //        {
        //            var attendance = new Attendance
        //            {
        //                GroupId = item.GroupId,
        //                SupervisorId = supervisorId,
        //                Date = today,
        //                Status = item.Status
        //            };

        //            db.Attendances.Add(attendance);
        //        }
        //    }

        //    db.SaveChanges();
        //    ViewBag.Message = "Attendance marked successfully!";

        //    var groups = db.Supervisors
        //                   .Where(s => s.SupervisorId == supervisorId)
        //                   .SelectMany(s => s.Groups)
        //                   .ToList();

        //    return View(groups);
        //}



        // Supervisor Attendance Page
        //public ActionResult SupervisorAttendance()
        //{
        //    // Check if SupervisorId exists in the session
        //    if (Session["SupervisorId"] == null)
        //        return RedirectToAction("SupervisorLogin");

        //    var supervisorId = (int)Session["SupervisorId"];

        //    // Get the groups assigned to the supervisor (based on the supervisorId)
        //    var assignedGroups = db.Supervisors
        //                            .Where(s => s.SupervisorId == supervisorId)
        //                            .SelectMany(s => s.Groups)
        //                            .ToList();

        //    // Null check for assigned groups
        //    if (assignedGroups == null || assignedGroups.Count == 0)
        //    {
        //        ViewBag.Message = "No groups assigned to this supervisor.";
        //        return View();
        //    }

        //    // Pass the assigned groups to ViewBag for dropdown population
        //    ViewBag.Groups = new SelectList(assignedGroups, "GroupId", "GroupName");

        //    return View();
        //}

        //[HttpPost]
        //public ActionResult SupervisorAttendance(int groupId, bool status)
        //{
        //    // Check if SupervisorId exists in the session
        //    if (Session["SupervisorId"] == null)
        //        return RedirectToAction("SupervisorLogin");

        //    var supervisorId = (int)Session["SupervisorId"];

        //    // Get the list of groupIds assigned to the supervisor
        //    var assignedGroupIds = db.Supervisors
        //                            .Where(s => s.SupervisorId == supervisorId)
        //                            .SelectMany(s => s.Groups)  // Get all groups assigned to the supervisor
        //                            .Select(g => g.GroupId)
        //                            .ToList();

        //    // Null check for assigned group ids
        //    if (assignedGroupIds == null || assignedGroupIds.Count == 0)
        //    {
        //        ViewBag.Message = "No groups assigned to this supervisor.";
        //        return View();
        //    }

        //    // Check if the selected groupId is among the assigned groups
        //    if (!assignedGroupIds.Contains(groupId))
        //    {
        //        // Provide feedback if the supervisor is not assigned to this group
        //        ViewBag.Message = "You are not assigned to this group.";

        //        // Get the list of all groups assigned to the supervisor and pass it to the dropdown
        //        var groups = db.Supervisors
        //                       .Where(s => s.SupervisorId == supervisorId)
        //                       .SelectMany(s => s.Groups)
        //                       .ToList();

        //        // Null check for groups
        //        if (groups == null || groups.Count == 0)
        //        {
        //            ViewBag.Message = "No groups assigned to this supervisor.";
        //            return View();
        //        }

        //        ViewBag.Groups = new SelectList(groups, "GroupId", "GroupName");
        //        return View();
        //    }

        //    // Proceed to mark attendance for the selected group if the supervisor is assigned
        //    var attendance = new Attendance
        //    {
        //        GroupId = groupId,
        //        SupervisorId = supervisorId,
        //        Date = DateTime.Today,
        //        Status = status
        //    };

        //    // Add attendance record to the database and save
        //    db.Attendances.Add(attendance);
        //    db.SaveChanges();

        //    // Provide success feedback
        //    ViewBag.Message = "Attendance marked successfully!";

        //    // Populate the group dropdown again with the assigned groups
        //    ViewBag.Groups = new SelectList(db.Groups.Where(g => assignedGroupIds.Contains(g.GroupId)), "GroupId", "GroupName");

        //    return View();
        //}



        //[HttpGet]

        //public ActionResult AssignTask()
        //{
        //    if (Session["SupervisorId"] == null)
        //        return RedirectToAction("SupervisorLogin");

        //    int supervisorId = (int)Session["SupervisorId"];

        //    var groups = db.Groups
        //                   .Where(g => g.SupervisorId == supervisorId && !g.IsTerminated)
        //                   .ToList();

        //    ViewBag.Groups = new SelectList(groups, "GroupId", "GroupName");
        //    return View();
        //}

        //[HttpPost]
        //public ActionResult AssignTask(Task task, HttpPostedFileBase file)
        //{
        //    if (Session["SupervisorId"] == null)
        //        return RedirectToAction("SupervisorLogin");

        //    const int maxFileSize = 50 * 1024 * 1024;

        //    var group = db.Groups.FirstOrDefault(g => g.GroupId == task.GroupId);
        //    if (group == null || group.IsTerminated)
        //    {
        //        ModelState.AddModelError("GroupId", "The selected group is terminated.");
        //        int supervisorId = (int)Session["SupervisorId"];
        //        var activeGroups = db.Groups
        //                             .Where(g => g.SupervisorId == supervisorId && !g.IsTerminated)
        //                             .ToList();
        //        ViewBag.Groups = new SelectList(activeGroups, "GroupId", "GroupName");
        //        return View(task);
        //    }

        //    if (file == null || file.ContentLength == 0)
        //    {
        //        ModelState.AddModelError("File", "Please upload a valid file.");
        //    }
        //    else if (file.ContentLength > maxFileSize)
        //    {
        //        ModelState.AddModelError("File", "File size exceeds 50 MB.");
        //    }

        //    if (!ModelState.IsValid)
        //    {
        //        int supervisorId = (int)Session["SupervisorId"];
        //        var activeGroups = db.Groups
        //                             .Where(g => g.SupervisorId == supervisorId && !g.IsTerminated)
        //                             .ToList();
        //        ViewBag.Groups = new SelectList(activeGroups, "GroupId", "GroupName");
        //        return View(task);
        //    }

        //    try
        //    {
        //        string uploadsPath = Server.MapPath("~/Uploads");
        //        if (!Directory.Exists(uploadsPath))
        //        {
        //            Directory.CreateDirectory(uploadsPath);
        //        }

        //        string filePath = Path.Combine(uploadsPath, Path.GetFileName(file.FileName));
        //        file.SaveAs(filePath);
        //        task.FilePath = "/Uploads/" + Path.GetFileName(file.FileName);

        //        db.Tasks.Add(task);
        //        db.SaveChanges();

        //        TempData["SuccessMessage"] = "Task assigned successfully!";
        //        return RedirectToAction("AssignTask");
        //    }
        //    catch (Exception ex)
        //    {
        //        ModelState.AddModelError("", $"File save error: {ex.Message}");
        //        int supervisorId = (int)Session["SupervisorId"];
        //        var activeGroups = db.Groups
        //                             .Where(g => g.SupervisorId == supervisorId && !g.IsTerminated)
        //                             .ToList();
        //        ViewBag.Groups = new SelectList(activeGroups, "GroupId", "GroupName");
        //        return View(task);
        //    }
        //}


        //public ActionResult AssignTask()
        //{
        //    if (Session["SupervisorId"] == null)
        //        return RedirectToAction("SupervisorLogin");

        //    int supervisorId = (int)Session["SupervisorId"];
        //    var groups = db.Groups.Where(g => g.SupervisorId == supervisorId).ToList();
        //    ViewBag.Groups = new SelectList(groups, "GroupID", "GroupName");
        //    return View();
        //}

        //[HttpPost]
        //[HttpPost]

        ////[HttpPost]
        //public ActionResult AssignTask(Task task, HttpPostedFileBase file)
        //{
        //    if (Session["SupervisorId"] == null)
        //        return RedirectToAction("SupervisorLogin");

        //    const int maxFileSize = 50 * 1024 * 1024; // 50 MB
        //    if (file != null && file.ContentLength > maxFileSize)
        //    {
        //        ModelState.AddModelError("File", "The file size exceeds the maximum allowed limit of 50 MB.");
        //        return View(task);
        //    }

        //    if (file != null && file.ContentLength > 0)
        //    {
        //        try
        //        {
        //            // Save the file
        //            string uploadsPath = Server.MapPath("~/Uploads");
        //            if (!Directory.Exists(uploadsPath))
        //            {
        //                Directory.CreateDirectory(uploadsPath);
        //            }

        //            string filePath = Path.Combine(uploadsPath, Path.GetFileName(file.FileName));
        //            file.SaveAs(filePath);

        //            task.FilePath = "/Uploads/" + Path.GetFileName(file.FileName);

        //            db.Tasks.Add(task);
        //            db.SaveChanges();

        //            TempData["SuccessMessage"] = "Task assigned successfully!";  // Set success message
        //            return RedirectToAction("AssignTask");  // Redirect to same page to display the message
        //        }
        //        catch (Exception ex)
        //        {
        //            ModelState.AddModelError("", $"An error occurred while saving the file: {ex.Message}");
        //            return View(task);
        //        }
        //    }

        //    ModelState.AddModelError("File", "Please upload a valid file.");
        //    return View(task);
        //}

        //public ActionResult AssignTask(Task task, HttpPostedFileBase file)
        //{
        //    if (Session["SupervisorId"] == null)
        //        return RedirectToAction("SupervisorLogin");

        //    if (file != null && file.ContentLength > 0)
        //    {
        //        // Validate file size
        //        int maxFileSize = 50 * 1024 * 1024; // 20 MB
        //        if (file.ContentLength > maxFileSize)
        //        {
        //            ModelState.AddModelError("File", "The file size must not exceed 20 MB.");
        //            return View(task);
        //        }

        //        // Save the file
        //        string uploadsPath = Server.MapPath("~/Uploads");
        //        if (!Directory.Exists(uploadsPath))
        //        {
        //            Directory.CreateDirectory(uploadsPath);
        //        }

        //        string filePath = Path.Combine(uploadsPath, Path.GetFileName(file.FileName));
        //        file.SaveAs(filePath);

        //        task.FilePath = "/Uploads/" + Path.GetFileName(file.FileName);

        //        // Ensure Deadline is valid
        //        if (task.Deadline == DateTime.MinValue)
        //        {
        //            task.Deadline = DateTime.Now.AddDays(7); // Set default deadline
        //        }

        //        db.Tasks.Add(task);

        //        try
        //        {
        //            db.SaveChanges();
        //            TempData["SuccessMessage"] = "Task assigned successfully!";
        //            return RedirectToAction("AssignTask");
        //        }
        //        catch (Exception ex)
        //        {
        //            ModelState.AddModelError("", "An error occurred: " + ex.Message);
        //            return View(task);
        //        }
        //    }

        //    ModelState.AddModelError("File", "Please upload a valid file.");
        //    return View(task);
        //}



        //public ActionResult AssignTask()
        //{
        //    if (Session["SupervisorId"] == null)
        //        return RedirectToAction("SupervisorLogin");

        //    int supervisorId = (int)Session["SupervisorId"];
        //    var groups = db.Groups.Where(g => g.SupervisorId == supervisorId).ToList();
        //    ViewBag.Groups = new SelectList(groups, "GroupID", "GroupName");
        //    return View();
        //}

        //[HttpPost]
        //public ActionResult AssignTask(Task task, HttpPostedFileBase file)
        //{
        //    if (Session["SupervisorId"] == null)
        //        return RedirectToAction("SupervisorLogin");

        //    if (ModelState.IsValid && file != null)
        //    {
        //        // Get the path for the "Uploads" directory
        //        string uploadsPath = Server.MapPath("~/Uploads");

        //        // Check if the directory exists, if not, create it
        //        if (!Directory.Exists(uploadsPath))
        //        {
        //            Directory.CreateDirectory(uploadsPath);
        //        }

        //        // Combine the path with the file name
        //        string filePath = Path.Combine(uploadsPath, Path.GetFileName(file.FileName));

        //        // Save the file
        //        file.SaveAs(filePath);

        //        // Save the file path to the Task object
        //        task.FilePath = "/Uploads/" + Path.GetFileName(file.FileName);

        //        db.Tasks.Add(task);
        //        db.SaveChanges();
        //        ViewBag.Message = "Task assigned successfully!";
        //    }

        //    int supervisorId = (int)Session["SupervisorId"];
        //    var groups = db.Groups.Where(g => g.SupervisorId == supervisorId).ToList();
        //    ViewBag.Groups = new SelectList(groups, "GroupID", "GroupName");
        //    TempData["SuccessMessage"] = "Task assigned successfully!";
        //    return RedirectToAction("AssignTask");

        //    TempData["ErrorMessage"] = "There was an error assigning the task. Please try again.";
        //    return RedirectToAction("AssignTask");

        //    return View(task);
        //}


        // View Submissions
        public ActionResult SelectGroup()
        {
            if (Session["SupervisorId"] == null)
                return RedirectToAction("SupervisorLogin");

            // Fetch the list of groups assigned to the supervisor
            int supervisorId = (int)Session["SupervisorId"];
            var groups = db.Groups.Where(g => g.SupervisorId == supervisorId).ToList();

            // Create a SelectList and pass it to the view
            ViewBag.Groups = new SelectList(groups, "GroupID", "GroupName");

            return View();
        }


        // Action to view submissions for the selected group
        public ActionResult ViewSubmissions(int groupId)
        {
            if (Session["SupervisorId"] == null)
                return RedirectToAction("SupervisorLogin");

            // Fetch tasks for the selected group
            var submissions = db.Tasks
                .Where(t => t.GroupId == groupId && t.SubmittedFilePath != null)
                .ToList();

            return View(submissions);
        }

        // Action to add remark to a task
        [HttpPost]
        public ActionResult AddRemark(int taskId, string remark)
        {
            if (Session["SupervisorId"] == null)
                return RedirectToAction("SupervisorLogin");

            var task = db.Tasks.Find(taskId);
            if (task != null)
            {
                task.Remark = remark;
                db.SaveChanges();
                ViewBag.Message = "Remark added successfully!";
            }

            return RedirectToAction("ViewSubmissions", new { groupId = task.GroupId });
        }
        [HttpGet]
        public ActionResult ViewGroupProjects()
        {
            int supervisorId = (int)Session["SupervisorId"];

            // Get all group IDs supervised by the current supervisor
            var groupIds = db.Groups
                             .Where(g => g.SupervisorId == supervisorId)
                             .Select(g => g.GroupId)
                             .ToList();

            // Get all projects submitted by those groups
            var projects = db.Projects
                             .Where(p => groupIds.Contains(p.GroupId))
                             .ToList();

            // Get group names in advance
            var groups = db.Groups
                           .Where(g => groupIds.Contains(g.GroupId))
                           .ToList();

            // Map data to the view model
            var model = projects.Select(p => new GroupProjectsViewModel
            {
                ProjectTitle = p.Title,
                Description = p.Description,
                SubmissionDate = p.SubmissionDate,
                SubmissionFilePath = p.SubmissionFilePath,
                GroupName = groups.FirstOrDefault(g => g.GroupId == p.GroupId)?.GroupName
            }).ToList();

            return View(model);
        }

        public ActionResult TerminateGroupView()
        {
            // Check if supervisor is logged in
            if (Session["SupervisorId"] == null)
                return RedirectToAction("SupervisorLogin");

            // Get the logged-in supervisor's ID
            int supervisorId = Convert.ToInt32(Session["SupervisorId"]);

            // Get all groups assigned to this supervisor
            var groups = db.Groups.Where(g => g.SupervisorId == supervisorId && g.IsTerminated == false).ToList();

            // Pass the list of groups to the view
            ViewBag.Groups = new SelectList(groups, "GroupId", "GroupName");

            return View();
        }

        [HttpPost]
        public ActionResult TerminateGroup(int groupId)
        {
            // Check if supervisor is logged in
            if (Session["SupervisorId"] == null)
                return RedirectToAction("SupervisorLogin");

            // Get the logged-in supervisor's ID
            int supervisorId = Convert.ToInt32(Session["SupervisorId"]);

            // Find the group by groupId
            var group = db.Groups.FirstOrDefault(g => g.GroupId == groupId);
            if (group == null)
            {
                // Handle case where group does not exist
                return HttpNotFound();
            }

            // Ensure that the group is assigned to the supervisor
            if (group.SupervisorId != supervisorId)
            {
                // Handle unauthorized attempt
                return RedirectToAction("Unauthorized");
            }

            // Terminate the group (set IsTerminated to true)
            group.IsTerminated = true;

            // Save changes to the database
            db.SaveChanges();

            // Redirect to the dashboard or another page after terminating the group
            return RedirectToAction("Dashboard");
        }





    }
}