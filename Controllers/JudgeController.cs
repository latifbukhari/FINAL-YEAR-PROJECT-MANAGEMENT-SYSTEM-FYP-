using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebApplication13.Models;

namespace WebApplication13.Controllers
{
    public class JudgeController : Controller
    {
        // GET: Judge
        private DbContext db = new DbContext();

        public ActionResult Login()
        {
            return View();
        }

        // POST: Judge/Login
        [HttpPost]
        public ActionResult Login(string Name, string Password)
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Password))
            {
                ViewBag.ErrorMessage = "Username and password are required.";
                return View();
            }

            var judge = db.Judges.FirstOrDefault(j => j.Name == Name && j.password == Password);

            if (judge == null)
            {
                ViewBag.ErrorMessage = "Invalid username or password!";
                return View();
            }

            // Store Judge ID and Jury ID in Session
            Session["JudgeId"] = judge.JudgeId;
            Session["JuryId"] = judge.JuryId;

            return RedirectToAction("Dashboard");
        }


        //public ActionResult Login(string Name)
        //{
        //    var judge = db.Judges.FirstOrDefault(j => j.Name == Name);

        //    if (judge == null)
        //    {
        //        TempData["Error"] = "Judge not found!";
        //        return View();
        //    }

        //    // Store Judge ID and Jury ID in Session
        //    Session["JudgeId"] = judge.JudgeId;
        //    Session["JuryId"] = judge.JuryId; // Store assigned Jury ID

        //    return RedirectToAction("Dashboard");
        //}
        public ActionResult Dashboard()
        {
            int? judgeId = Session["JudgeId"] as int?;
            if (judgeId == null)
            {
                TempData["Error"] = "You must log in first!";
                return RedirectToAction("Login");
            }

            return View("Dashboard");
        }

        // GET: Judge/ViewAssignedGroups
        public ActionResult ViewAssignedGroups()
        {
            int? juryId = Session["JuryId"] as int?;
            if (juryId == null)
            {
                TempData["Error"] = "You are not assigned to a Jury!";
                return RedirectToAction("Login");
            }

            var assignedGroups = db.Groups.Where(g => g.JuryId == juryId).ToList();
            return View(assignedGroups);
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        //public ActionResult ReviewProposals()
        //{
        //    if (Session["JuryId"] == null || Session["JudgeId"] == null)
        //        return RedirectToAction("JuryLogin");

        //    int juryId = Convert.ToInt32(Session["JuryId"]);
        //    int judgeId = Convert.ToInt32(Session["JudgeId"]);

        //    // Fetch proposals assigned to this jury, that judge hasn't reviewed yet
        //    var proposals = db.Proposals
        //        .Where(p => p.JuryId == juryId && p.Status == "Pending" &&
        //                    !p.JudgeReviews.Any(jr => jr.JudgeId == judgeId))
        //        .ToList();

        //    return View(proposals);
        //}

        [HttpGet]
        // GET: Judge/ReviewProposals
        // GET: Judge/ReviewProposals
        //public ActionResult ReviewProposals()
        //{
        //    int judgeId = (int)Session["JudgeId"]; // Assuming JudgeId stored in session after login

        //    // Get the jury id of current judge
        //    var juryId = db.Judges.Where(j => j.JudgeId == judgeId).Select(j => j.JuryId).FirstOrDefault();

        //    // Get proposals assigned to this jury which are pending AND not already reviewed by this judge
        //    var proposals = db.Proposals
        //        .Where(p => p.JuryId == juryId && p.Status == "Pending"
        //            && !db.judgeReviews.Any(jr => jr.ProposalId == p.ProposalId && jr.JudgeId == judgeId))
        //        .ToList();

        //    return View(proposals);
        //}
        // GET: Judge/ReviewProposals
        //public ActionResult ReviewProposals()
        //{
        //    int judgeId = (int)Session["JudgeId"]; // Assuming JudgeId stored in session after login

        //    // Get the jury id of the current judge
        //    var juryId = db.Judges.Where(j => j.JudgeId == judgeId).Select(j => j.JuryId).FirstOrDefault();

        //    // Get proposals assigned to this jury which are pending AND not already reviewed by this judge
        //    var proposals = db.Proposals
        //        .Where(p => p.JuryId == juryId && p.Status == "Pending"
        //            && !db.judgeReviews.Any(jr => jr.ProposalId == p.ProposalId && jr.JudgeId == judgeId))
        //        .ToList();

        //    // Check if the judge has already approved any proposal
        //    bool hasApproved = db.judgeReviews.Any(jr => jr.JudgeId == judgeId && jr.Decision == "Approved");

        //    // Pass the approval status to the view
        //    ViewBag.HasApproved = hasApproved;

        //    return View(proposals);
        //}

        //// POST: Judge/ReviewProposals
        //[HttpPost]
        //public ActionResult ReviewProposals(int proposalId, string action)
        //{
        //    int judgeId = (int)Session["JudgeId"]; // Get JudgeId from session

        //    // Check if the judge has already reviewed this proposal
        //    bool alreadyReviewed = db.judgeReviews.Any(jr => jr.ProposalId == proposalId && jr.JudgeId == judgeId);

        //    if (alreadyReviewed)
        //    {
        //        TempData["Error"] = "You have already reviewed this proposal.";
        //        return RedirectToAction("ReviewProposals");
        //    }

        //    // Count how many proposals the judge has already approved and rejected
        //    int approvedCount = db.judgeReviews.Count(jr => jr.JudgeId == judgeId && jr.Decision == "Approved");
        //    int rejectedCount = db.judgeReviews.Count(jr => jr.JudgeId == judgeId && jr.Decision == "Rejected");

        //    // Judge can approve only one proposal
        //    if (action == "Approve" && approvedCount >= 1)
        //    {
        //        TempData["Error"] = "You can only approve one proposal.";
        //        return RedirectToAction("ReviewProposals");
        //    }

        //    // Judge can reject only up to three proposals
        //    if (action == "Reject" && rejectedCount >= 3)
        //    {
        //        TempData["Error"] = "You can only reject up to three proposals.";
        //        return RedirectToAction("ReviewProposals");
        //    }

        //    // Save the judge's review
        //    var review = new JudgeReview
        //    {
        //        ProposalId = proposalId,
        //        JudgeId = judgeId,
        //        Decision = action == "Approve" ? "Approved" : "Rejected"
        //    };
        //    db.judgeReviews.Add(review);
        //    db.SaveChanges();

        //    // Now check how many total reviews are there for this proposal
        //    var totalReviews = db.judgeReviews.Where(jr => jr.ProposalId == proposalId).ToList();

        //    if (totalReviews.Count == 3) // All 3 judges have reviewed
        //    {
        //        int approvals = totalReviews.Count(r => r.Decision == "Approved");
        //        var proposal = db.Proposals.Find(proposalId);

        //        if (approvals >= 2) // If 2 or more approvals, the proposal is approved
        //        {
        //            proposal.Status = "Approved";
        //        }
        //        else if (approvals == 1) // If only 1 approval, and 2 rejections, it is rejected
        //        {
        //            proposal.Status = "Rejected";
        //        }
        //        else if (approvals == 0) // If no approvals, proposal is rejected
        //        {
        //            proposal.Status = "Rejected";
        //        }

        //        // Handling tie situation (e.g., 2 "Approved", 1 "Rejected")
        //        else if (approvals == 1 && totalReviews.Count(r => r.Decision == "Rejected") == 2)
        //        {
        //            proposal.Status = "Tie - Re-vote Required"; // Can ask for re-vote
        //        }

        //        db.SaveChanges();
        //    }

        //    TempData["Success"] = $"Proposal {(action == "Approve" ? "approved" : "rejected")} successfully.";
        //    return RedirectToAction("ReviewProposals");
        //}
        public ActionResult ReviewProposals()
        {
            if (Session["JuryId"] == null || Session["JudgeId"] == null)
                return RedirectToAction("JuryLogin");

            int juryId = Convert.ToInt32(Session["JuryId"]);
            int judgeId = Convert.ToInt32(Session["JudgeId"]);

            // Fetch proposals assigned to this jury, that judge hasn't reviewed yet
            var proposals = db.Proposals
                .Where(p => p.JuryId == juryId && p.Status == "Pending" &&
                            !p.JudgeReviews.Any(jr => jr.JudgeId == judgeId))
                .ToList();
          
            return View(proposals);
        }

        [HttpPost]
        public ActionResult ReviewProposals(int proposalId, string action)
        {
            if (Session["JudgeId"] == null)
                return RedirectToAction("JuryLogin");

            int judgeId = Convert.ToInt32(Session["JudgeId"]);

            var proposal = db.Proposals.Find(proposalId);
            if (proposal == null)
                return HttpNotFound();

            int groupId = proposal.GroupId;

            // Check if this judge has already APPROVED a proposal for this group
            bool alreadyApprovedInGroup = (from jr in db.judgeReviews
                                           join p in db.Proposals on jr.ProposalId equals p.ProposalId
                                           where jr.JudgeId == judgeId && p.GroupId == groupId && jr.Decision == "Approved"
                                           select jr).Any();

            if (alreadyApprovedInGroup && action == "Approve")
            {
                TempData["Error"] = "You have already approved a proposal for this group.";
                return RedirectToAction("ReviewProposals");
            }

            // Check if already reviewed this specific proposal
            if (db.judgeReviews.Any(jr => jr.ProposalId == proposalId && jr.JudgeId == judgeId))
            {
                TempData["Error"] = "You have already reviewed this proposal.";
                return RedirectToAction("ReviewProposals");
            }

            // Save the judge's decision
            var review = new JudgeReview
            {
                ProposalId = proposalId,
                JudgeId = judgeId,
                Decision = (action == "Approve") ? "Approved" : "Rejected"
            };
            db.judgeReviews.Add(review);
            db.SaveChanges();

            // Now check if all 3 judges have reviewed all proposals
            var groupProposals = db.Proposals.Where(p => p.GroupId == groupId).ToList();

            // Check total reviews for the group
            int totalReviews = groupProposals.Sum(p => db.judgeReviews.Count(jr => jr.ProposalId == p.ProposalId));

            if (totalReviews >= 9) // 3 proposals × 3 judges = 9 reviews expected
            {
                // Find proposal with maximum approvals
                var proposalsWithVotes = groupProposals.Select(p => new
                {
                    Proposal = p,
                    Approvals = db.judgeReviews.Count(jr => jr.ProposalId == p.ProposalId && jr.Decision == "Approved"),
                    Rejections = db.judgeReviews.Count(jr => jr.ProposalId == p.ProposalId && jr.Decision == "Rejected")
                }).ToList();

                // Find max approvals
                int maxApprovals = proposalsWithVotes.Max(x => x.Approvals);

                // Find proposals that have max approvals (in case of tie)
                var topProposals = proposalsWithVotes.Where(x => x.Approvals == maxApprovals).ToList();

                // Select proposal with lowest ProposalId in case of tie
                var finalProposal = topProposals.OrderBy(x => x.Proposal.ProposalId).FirstOrDefault();

                if (finalProposal != null)
                {
                    // Approve the selected proposal
                    finalProposal.Proposal.Status = "Approved";
                    finalProposal.Proposal.ApprovalsCount = finalProposal.Approvals;
                    finalProposal.Proposal.RejectionsCount = finalProposal.Rejections;

                    // Reject the other proposals
                    var rejectedProposals = groupProposals.Where(p => p.ProposalId != finalProposal.Proposal.ProposalId).ToList();
                    foreach (var rejected in rejectedProposals)
                    {
                        rejected.Status = "Rejected";
                    }

                    db.SaveChanges();
                }
            }

            return RedirectToAction("ReviewProposals");
        }








        //public ActionResult ReviewProposals()
        //{
        //    if (Session["JuryId"] == null || Session["JudgeId"] == null)
        //        return RedirectToAction("JuryLogin");

        //    int juryId = Convert.ToInt32(Session["JuryId"]);
        //    int judgeId = Convert.ToInt32(Session["JudgeId"]);

        //    // Fetch proposals that belong to the jury and are still pending review by the judge
        //    var proposals = db.Proposals
        //        .Where(p => p.JuryId == juryId && p.Status == "Pending" &&
        //                    !p.JudgeReviews.Any(jr => jr.JudgeId == judgeId))
        //        .ToList();

        //    return View(proposals);
        //}
        //[HttpPost]
        //public ActionResult ReviewProposals(int proposalId, string action)
        //{
        //    if (Session["JudgeId"] == null)
        //        return RedirectToAction("JuryLogin");

        //    int judgeId = Convert.ToInt32(Session["JudgeId"]);

        //    var proposal = db.Proposals.Find(proposalId);
        //    if (proposal == null)
        //        return HttpNotFound();

        //    // Check if this judge already reviewed
        //    if (db.judgeReviews.Any(jr => jr.ProposalId == proposalId && jr.JudgeId == judgeId))
        //    {
        //        TempData["Error"] = "You have already reviewed this proposal.";
        //        return RedirectToAction("ReviewProposals");
        //    }

        //    // Record the judge's decision
        //    var review = new JudgeReview
        //    {
        //        ProposalId = proposalId,
        //        JudgeId = judgeId,
        //        Decision = (action == "Approve") ? "Approved" : "Rejected"
        //    };

        //    db.judgeReviews.Add(review);
        //    db.SaveChanges();

        //    // **Check if all three judges have reviewed the proposal**
        //    int totalReviews = db.judgeReviews.Count(jr => jr.ProposalId == proposalId);
        //    if (totalReviews >= 3)
        //    {
        //        // **Count approvals and rejections**
        //        int approvals = db.judgeReviews.Count(jr => jr.ProposalId == proposalId && jr.Decision == "Approved");
        //        int rejections = db.judgeReviews.Count(jr => jr.ProposalId == proposalId && jr.Decision == "Rejected");

        //        proposal.ApprovalsCount = approvals;
        //        proposal.RejectionsCount = rejections;

        //        // **Decide majority**
        //        if (approvals > rejections)
        //        {
        //            proposal.Status = "Approved";

        //            // Remove other proposals of the same group
        //            var otherProposals = db.Proposals
        //                .Where(p => p.GroupId == proposal.GroupId && p.ProposalId != proposalId)
        //                .ToList();
        //            db.Proposals.RemoveRange(otherProposals);
        //        }
        //        else
        //        {
        //            proposal.Status = "Rejected";
        //        }

        //        db.SaveChanges();
        //    }

        //    return RedirectToAction("ReviewProposals");
        //}




    }
}