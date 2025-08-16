namespace WebApplication13.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateModel : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Admins",
                c => new
                    {
                        AdminId = c.Int(nullable: false, identity: true),
                        Username = c.String(),
                        Password = c.String(),
                        Role = c.String(),
                    })
                .PrimaryKey(t => t.AdminId);
            
            CreateTable(
                "dbo.Attendances",
                c => new
                    {
                        AttendanceId = c.Int(nullable: false, identity: true),
                        GroupId = c.Int(nullable: false),
                        SupervisorId = c.Int(nullable: false),
                        Date = c.DateTime(nullable: false),
                        Status = c.Boolean(nullable: false),
                        Group_GroupId = c.Int(),
                    })
                .PrimaryKey(t => t.AttendanceId)
                .ForeignKey("dbo.Groups", t => t.Group_GroupId)
                .ForeignKey("dbo.Groups", t => t.GroupId)
                .ForeignKey("dbo.Supervisors", t => t.SupervisorId)
                .Index(t => t.GroupId)
                .Index(t => t.SupervisorId)
                .Index(t => t.Group_GroupId);
            
            CreateTable(
                "dbo.Groups",
                c => new
                    {
                        GroupId = c.Int(nullable: false, identity: true),
                        GroupName = c.String(nullable: false),
                        Password = c.String(),
                        SupervisorId = c.Int(nullable: false),
                        JuryId = c.Int(),
                        IsTerminated = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.GroupId)
                .ForeignKey("dbo.Juries", t => t.JuryId)
                .ForeignKey("dbo.Supervisors", t => t.SupervisorId, cascadeDelete: true)
                .Index(t => t.SupervisorId)
                .Index(t => t.JuryId);
            
            CreateTable(
                "dbo.Juries",
                c => new
                    {
                        JuryId = c.Int(nullable: false, identity: true),
                        JuryName = c.String(),
                    })
                .PrimaryKey(t => t.JuryId);
            
            CreateTable(
                "dbo.Judges",
                c => new
                    {
                        JudgeId = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        password = c.String(),
                        Email = c.String(),
                        PhoneNumber = c.String(),
                        JuryId = c.Int(),
                    })
                .PrimaryKey(t => t.JudgeId)
                .ForeignKey("dbo.Juries", t => t.JuryId)
                .Index(t => t.JuryId);
            
            CreateTable(
                "dbo.JudgeReviews",
                c => new
                    {
                        JudgeReviewId = c.Int(nullable: false, identity: true),
                        ProposalId = c.Int(nullable: false),
                        JudgeId = c.Int(nullable: false),
                        Decision = c.String(),
                    })
                .PrimaryKey(t => t.JudgeReviewId)
                .ForeignKey("dbo.Judges", t => t.JudgeId, cascadeDelete: true)
                .ForeignKey("dbo.Proposals", t => t.ProposalId, cascadeDelete: true)
                .Index(t => t.ProposalId)
                .Index(t => t.JudgeId);
            
            CreateTable(
                "dbo.Proposals",
                c => new
                    {
                        ProposalId = c.Int(nullable: false, identity: true),
                        GroupId = c.Int(nullable: false),
                        JuryId = c.Int(nullable: false),
                        ProposalTitle = c.String(),
                        ProposalDescription = c.String(),
                        Status = c.String(),
                        ApprovalsCount = c.Int(nullable: false),
                        RejectionsCount = c.Int(nullable: false),
                        FilePath = c.String(),
                    })
                .PrimaryKey(t => t.ProposalId)
                .ForeignKey("dbo.Groups", t => t.GroupId, cascadeDelete: true)
                .ForeignKey("dbo.Juries", t => t.JuryId, cascadeDelete: true)
                .Index(t => t.GroupId)
                .Index(t => t.JuryId);
            
            CreateTable(
                "dbo.Projects",
                c => new
                    {
                        ProjectID = c.Int(nullable: false, identity: true),
                        GroupId = c.Int(nullable: false),
                        Title = c.String(),
                        Description = c.String(),
                        SubmissionFilePath = c.String(),
                        SubmissionDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.ProjectID)
                .ForeignKey("dbo.Groups", t => t.GroupId, cascadeDelete: true)
                .Index(t => t.GroupId);
            
            CreateTable(
                "dbo.Students",
                c => new
                    {
                        StudentId = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        GroupId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.StudentId)
                .ForeignKey("dbo.Groups", t => t.GroupId)
                .Index(t => t.GroupId);
            
            CreateTable(
                "dbo.Supervisors",
                c => new
                    {
                        SupervisorId = c.Int(nullable: false, identity: true),
                        Username = c.String(),
                        Email = c.String(),
                        Password = c.String(),
                        Name = c.String(),
                        WhatsAppNumber = c.String(),
                    })
                .PrimaryKey(t => t.SupervisorId);
            
            CreateTable(
                "dbo.Tasks",
                c => new
                    {
                        TaskID = c.Int(nullable: false, identity: true),
                        Title = c.String(),
                        Description = c.String(),
                        Deadline = c.DateTime(nullable: false),
                        GroupId = c.Int(nullable: false),
                        FilePath = c.String(),
                        SubmittedFilePath = c.String(),
                        SubmissionDate = c.DateTime(),
                        Remark = c.String(),
                    })
                .PrimaryKey(t => t.TaskID)
                .ForeignKey("dbo.Groups", t => t.GroupId, cascadeDelete: true)
                .Index(t => t.GroupId);
            
            CreateTable(
                "dbo.Contacts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Email = c.String(nullable: false),
                        Message = c.String(nullable: false),
                        SubmittedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Attendances", "SupervisorId", "dbo.Supervisors");
            DropForeignKey("dbo.Attendances", "GroupId", "dbo.Groups");
            DropForeignKey("dbo.Tasks", "GroupId", "dbo.Groups");
            DropForeignKey("dbo.Groups", "SupervisorId", "dbo.Supervisors");
            DropForeignKey("dbo.Students", "GroupId", "dbo.Groups");
            DropForeignKey("dbo.Projects", "GroupId", "dbo.Groups");
            DropForeignKey("dbo.Judges", "JuryId", "dbo.Juries");
            DropForeignKey("dbo.Proposals", "JuryId", "dbo.Juries");
            DropForeignKey("dbo.JudgeReviews", "ProposalId", "dbo.Proposals");
            DropForeignKey("dbo.Proposals", "GroupId", "dbo.Groups");
            DropForeignKey("dbo.JudgeReviews", "JudgeId", "dbo.Judges");
            DropForeignKey("dbo.Groups", "JuryId", "dbo.Juries");
            DropForeignKey("dbo.Attendances", "Group_GroupId", "dbo.Groups");
            DropIndex("dbo.Tasks", new[] { "GroupId" });
            DropIndex("dbo.Students", new[] { "GroupId" });
            DropIndex("dbo.Projects", new[] { "GroupId" });
            DropIndex("dbo.Proposals", new[] { "JuryId" });
            DropIndex("dbo.Proposals", new[] { "GroupId" });
            DropIndex("dbo.JudgeReviews", new[] { "JudgeId" });
            DropIndex("dbo.JudgeReviews", new[] { "ProposalId" });
            DropIndex("dbo.Judges", new[] { "JuryId" });
            DropIndex("dbo.Groups", new[] { "JuryId" });
            DropIndex("dbo.Groups", new[] { "SupervisorId" });
            DropIndex("dbo.Attendances", new[] { "Group_GroupId" });
            DropIndex("dbo.Attendances", new[] { "SupervisorId" });
            DropIndex("dbo.Attendances", new[] { "GroupId" });
            DropTable("dbo.Contacts");
            DropTable("dbo.Tasks");
            DropTable("dbo.Supervisors");
            DropTable("dbo.Students");
            DropTable("dbo.Projects");
            DropTable("dbo.Proposals");
            DropTable("dbo.JudgeReviews");
            DropTable("dbo.Judges");
            DropTable("dbo.Juries");
            DropTable("dbo.Groups");
            DropTable("dbo.Attendances");
            DropTable("dbo.Admins");
        }
    }
}
