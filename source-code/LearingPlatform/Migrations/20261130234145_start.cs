using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LearingPlatform.Migrations
{
    /// <inheritdoc />
    public partial class start : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Admin",
                columns: table => new
                {
                    admin_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    first_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    second_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    age = table.Column<int>(type: "int", nullable: true),
                    date_joined = table.Column<DateOnly>(type: "date", nullable: false, defaultValueSql: "(CONVERT([date],getdate()))")
                        .Annotation("Relational:DefaultConstraintName", "DF_Admin_date_joined")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admin", x => x.admin_id);
                });

            migrationBuilder.CreateTable(
                name: "Guardian",
                columns: table => new
                {
                    guardian_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    first_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    second_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guardian", x => x.guardian_id);
                });

            migrationBuilder.CreateTable(
                name: "Teachers",
                columns: table => new
                {
                    teacher_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    first_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    second_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    age = table.Column<int>(type: "int", nullable: true),
                    experience_year = table.Column<int>(type: "int", nullable: true, defaultValue: 0)
                        .Annotation("Relational:DefaultConstraintName", "DF_Teachers_experience"),
                    degree = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    school = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teachers", x => x.teacher_id);
                });

            migrationBuilder.CreateTable(
                name: "TeachingAssistant",
                columns: table => new
                {
                    assistant_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    first_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    second_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    age = table.Column<int>(type: "int", nullable: true),
                    degree = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeachingAssistant", x => x.assistant_id);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    student_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    first_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    second_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    age = table.Column<int>(type: "int", nullable: true),
                    study_year = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    school = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    guardian_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.student_id);
                    table.ForeignKey(
                        name: "FK_Students_Guardian",
                        column: x => x.guardian_id,
                        principalTable: "Guardian",
                        principalColumn: "guardian_id");
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    course_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    grade = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    url_image = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    term = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Pending")
                        .Annotation("Relational:DefaultConstraintName", "DF_Courses_status"),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_Courses_created_at"),
                    life_cycle_start_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    isMandatory = table.Column<bool>(type: "bit", nullable: false),
                    teacher_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.course_id);
                    table.ForeignKey(
                        name: "FK_Courses_Teachers",
                        column: x => x.teacher_id,
                        principalTable: "Teachers",
                        principalColumn: "teacher_id");
                });

            migrationBuilder.CreateTable(
                name: "FeedbackTicket",
                columns: table => new
                {
                    ticket_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    target_role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Pending")
                        .Annotation("Relational:DefaultConstraintName", "DF_FeedbackTicket_status"),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_FeedbackTicket_created"),
                    submitter_student_id = table.Column<int>(type: "int", nullable: true),
                    submitter_teacher_id = table.Column<int>(type: "int", nullable: true),
                    resolved_by_admin_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeedbackTicket", x => x.ticket_id);
                    table.ForeignKey(
                        name: "FK_FeedbackTicket_Admin",
                        column: x => x.resolved_by_admin_id,
                        principalTable: "Admin",
                        principalColumn: "admin_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_FeedbackTicket_Students",
                        column: x => x.submitter_student_id,
                        principalTable: "Students",
                        principalColumn: "student_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeedbackTicket_Teachers",
                        column: x => x.submitter_teacher_id,
                        principalTable: "Teachers",
                        principalColumn: "teacher_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Monitorship",
                columns: table => new
                {
                    guardian_id = table.Column<int>(type: "int", nullable: false),
                    student_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Monitorship", x => new { x.guardian_id, x.student_id });
                    table.ForeignKey(
                        name: "FK_Monitorship_Guardian",
                        column: x => x.guardian_id,
                        principalTable: "Guardian",
                        principalColumn: "guardian_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Monitorship_Students",
                        column: x => x.student_id,
                        principalTable: "Students",
                        principalColumn: "student_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Course_TA",
                columns: table => new
                {
                    course_id = table.Column<int>(type: "int", nullable: false),
                    assistant_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Course_TA", x => new { x.course_id, x.assistant_id });
                    table.ForeignKey(
                        name: "FK_Course_TA_Courses",
                        column: x => x.course_id,
                        principalTable: "Courses",
                        principalColumn: "course_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Course_TA_TeachingAssistant",
                        column: x => x.assistant_id,
                        principalTable: "TeachingAssistant",
                        principalColumn: "assistant_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseReview",
                columns: table => new
                {
                    review_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    rating_value = table.Column<int>(type: "int", nullable: false),
                    written_review = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Visible")
                        .Annotation("Relational:DefaultConstraintName", "DF_CourseReview_status"),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_CourseReview_created"),
                    student_id = table.Column<int>(type: "int", nullable: false),
                    course_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseReview", x => x.review_id);
                    table.ForeignKey(
                        name: "FK_CourseReview_Courses",
                        column: x => x.course_id,
                        principalTable: "Courses",
                        principalColumn: "course_id");
                    table.ForeignKey(
                        name: "FK_CourseReview_Students",
                        column: x => x.student_id,
                        principalTable: "Students",
                        principalColumn: "student_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Enrollment",
                columns: table => new
                {
                    enrollment_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    date = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_Enrollment_date"),
                    access_status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Active")
                        .Annotation("Relational:DefaultConstraintName", "DF_Enrollment_access"),
                    enrollment_type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    student_id = table.Column<int>(type: "int", nullable: false),
                    course_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enrollment", x => x.enrollment_id);
                    table.ForeignKey(
                        name: "FK_Enrollment_Courses",
                        column: x => x.course_id,
                        principalTable: "Courses",
                        principalColumn: "course_id");
                    table.ForeignKey(
                        name: "FK_Enrollment_Students",
                        column: x => x.student_id,
                        principalTable: "Students",
                        principalColumn: "student_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Modules",
                columns: table => new
                {
                    module_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    module_order = table.Column<int>(type: "int", nullable: false),
                    release_type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Progressive")
                        .Annotation("Relational:DefaultConstraintName", "DF_Modules_release"),
                    course_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modules", x => x.module_id);
                    table.ForeignKey(
                        name: "FK_Modules_Courses",
                        column: x => x.course_id,
                        principalTable: "Courses",
                        principalColumn: "course_id");
                });

            migrationBuilder.CreateTable(
                name: "PaymentTransaction",
                columns: table => new
                {
                    payment_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Pending")
                        .Annotation("Relational:DefaultConstraintName", "DF_Payment_status"),
                    hold_expires = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_Payment_created"),
                    student_id = table.Column<int>(type: "int", nullable: false),
                    course_id = table.Column<int>(type: "int", nullable: false),
                    teacher_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentTransaction", x => x.payment_id);
                    table.ForeignKey(
                        name: "FK_PaymentTransaction_Courses",
                        column: x => x.course_id,
                        principalTable: "Courses",
                        principalColumn: "course_id");
                    table.ForeignKey(
                        name: "FK_PaymentTransaction_Students",
                        column: x => x.student_id,
                        principalTable: "Students",
                        principalColumn: "student_id");
                    table.ForeignKey(
                        name: "FK_PaymentTransaction_Teachers",
                        column: x => x.teacher_id,
                        principalTable: "Teachers",
                        principalColumn: "teacher_id");
                });

            migrationBuilder.CreateTable(
                name: "Lesson",
                columns: table => new
                {
                    lesson_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    video_url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    lesson_order = table.Column<int>(type: "int", nullable: false),
                    module_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lesson", x => x.lesson_id);
                    table.ForeignKey(
                        name: "FK_Lesson_Modules",
                        column: x => x.module_id,
                        principalTable: "Modules",
                        principalColumn: "module_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuizModule",
                columns: table => new
                {
                    quiz_module_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    total_marks = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    quiz_order = table.Column<int>(type: "int", nullable: false, defaultValue: 1)
                        .Annotation("Relational:DefaultConstraintName", "DF_QuizModule_order"),
                    module_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizModule", x => x.quiz_module_id);
                    table.ForeignKey(
                        name: "FK_QuizModule_Modules",
                        column: x => x.module_id,
                        principalTable: "Modules",
                        principalColumn: "module_id");
                });

            migrationBuilder.CreateTable(
                name: "Assignment",
                columns: table => new
                {
                    assignment_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    instructions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    max_grade = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_Assignment_created_at"),
                    lesson_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assignment", x => x.assignment_id);
                    table.ForeignKey(
                        name: "FK_Assignment_Lesson",
                        column: x => x.lesson_id,
                        principalTable: "Lesson",
                        principalColumn: "lesson_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LessonProgress",
                columns: table => new
                {
                    progress_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "InProgress")
                        .Annotation("Relational:DefaultConstraintName", "DF_LessonProgress_status"),
                    last_accessed = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_LessonProgress_last_accessed"),
                    student_id = table.Column<int>(type: "int", nullable: false),
                    lesson_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LessonProgress", x => x.progress_id);
                    table.ForeignKey(
                        name: "FK_LessonProgress_Lesson",
                        column: x => x.lesson_id,
                        principalTable: "Lesson",
                        principalColumn: "lesson_id");
                    table.ForeignKey(
                        name: "FK_LessonProgress_Students",
                        column: x => x.student_id,
                        principalTable: "Students",
                        principalColumn: "student_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuizLesson",
                columns: table => new
                {
                    quiz_lesson_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    total_marks = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    quiz_order = table.Column<int>(type: "int", nullable: false, defaultValue: 1)
                        .Annotation("Relational:DefaultConstraintName", "DF_QuizLesson_order"),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    lesson_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizLesson", x => x.quiz_lesson_id);
                    table.ForeignKey(
                        name: "FK_QuizLesson_Lesson",
                        column: x => x.lesson_id,
                        principalTable: "Lesson",
                        principalColumn: "lesson_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssignmentSubmission",
                columns: table => new
                {
                    submission_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    grade = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Submitted")
                        .Annotation("Relational:DefaultConstraintName", "DF_Submission_status"),
                    submission_content_url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    submitted_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_Submission_submitted"),
                    feedback = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    graded_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    assignment_id = table.Column<int>(type: "int", nullable: false),
                    student_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssignmentSubmission", x => x.submission_id);
                    table.ForeignKey(
                        name: "FK_AssignmentSubmission_Assignment",
                        column: x => x.assignment_id,
                        principalTable: "Assignment",
                        principalColumn: "assignment_id");
                    table.ForeignKey(
                        name: "FK_AssignmentSubmission_Students",
                        column: x => x.student_id,
                        principalTable: "Students",
                        principalColumn: "student_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MCQ",
                columns: table => new
                {
                    mcq_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    question_text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    marks = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    question_order = table.Column<int>(type: "int", nullable: false),
                    quiz_module_id = table.Column<int>(type: "int", nullable: true),
                    quiz_lesson_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MCQ", x => x.mcq_id);
                    table.ForeignKey(
                        name: "FK_MCQ_QuizLesson",
                        column: x => x.quiz_lesson_id,
                        principalTable: "QuizLesson",
                        principalColumn: "quiz_lesson_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MCQ_QuizModule",
                        column: x => x.quiz_module_id,
                        principalTable: "QuizModule",
                        principalColumn: "quiz_module_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuestionWritten",
                columns: table => new
                {
                    written_question_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    question_text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    marks = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    question_order = table.Column<int>(type: "int", nullable: false),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Active")
                        .Annotation("Relational:DefaultConstraintName", "DF_QuestionWritten_status"),
                    quiz_module_id = table.Column<int>(type: "int", nullable: true),
                    quiz_lesson_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionWritten", x => x.written_question_id);
                    table.ForeignKey(
                        name: "FK_QuestionWritten_QuizLesson",
                        column: x => x.quiz_lesson_id,
                        principalTable: "QuizLesson",
                        principalColumn: "quiz_lesson_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuestionWritten_QuizModule",
                        column: x => x.quiz_module_id,
                        principalTable: "QuizModule",
                        principalColumn: "quiz_module_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuizAttempt",
                columns: table => new
                {
                    attempt_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    started_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_QuizAttempt_started"),
                    submitted_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    attempt_number = table.Column<int>(type: "int", nullable: false, defaultValue: 1)
                        .Annotation("Relational:DefaultConstraintName", "DF_QuizAttempt_number"),
                    grade = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    feedback = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    student_id = table.Column<int>(type: "int", nullable: false),
                    quiz_module_id = table.Column<int>(type: "int", nullable: true),
                    quiz_lesson_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizAttempt", x => x.attempt_id);
                    table.ForeignKey(
                        name: "FK_QuizAttempt_QuizLesson",
                        column: x => x.quiz_lesson_id,
                        principalTable: "QuizLesson",
                        principalColumn: "quiz_lesson_id");
                    table.ForeignKey(
                        name: "FK_QuizAttempt_QuizModule",
                        column: x => x.quiz_module_id,
                        principalTable: "QuizModule",
                        principalColumn: "quiz_module_id");
                    table.ForeignKey(
                        name: "FK_QuizAttempt_Students",
                        column: x => x.student_id,
                        principalTable: "Students",
                        principalColumn: "student_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Choices",
                columns: table => new
                {
                    choice_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    choice_text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    choice_order = table.Column<int>(type: "int", nullable: false),
                    is_correct = table.Column<bool>(type: "bit", nullable: false),
                    mcq_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Choices", x => x.choice_id);
                    table.ForeignKey(
                        name: "FK_Choices_MCQ",
                        column: x => x.mcq_id,
                        principalTable: "MCQ",
                        principalColumn: "mcq_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Assignment_LessonId",
                table: "Assignment",
                column: "lesson_id");

            migrationBuilder.CreateIndex(
                name: "IX_AssignmentSubmission_AssignmentId",
                table: "AssignmentSubmission",
                column: "assignment_id");

            migrationBuilder.CreateIndex(
                name: "IX_AssignmentSubmission_StudentId",
                table: "AssignmentSubmission",
                column: "student_id");

            migrationBuilder.CreateIndex(
                name: "UQ_Choices_Order",
                table: "Choices",
                columns: new[] { "mcq_id", "choice_order" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CourseTA_AssistantId",
                table: "Course_TA",
                column: "assistant_id");

            migrationBuilder.CreateIndex(
                name: "IX_CourseReview_CourseId",
                table: "CourseReview",
                column: "course_id");

            migrationBuilder.CreateIndex(
                name: "UQ_CourseReview_Student_Course",
                table: "CourseReview",
                columns: new[] { "student_id", "course_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Courses_TeacherId",
                table: "Courses",
                column: "teacher_id");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollment_CourseId",
                table: "Enrollment",
                column: "course_id");

            migrationBuilder.CreateIndex(
                name: "UQ_Enrollment_Student_Course",
                table: "Enrollment",
                columns: new[] { "student_id", "course_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackTicket_AdminId",
                table: "FeedbackTicket",
                column: "resolved_by_admin_id",
                filter: "([resolved_by_admin_id] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackTicket_StudentId",
                table: "FeedbackTicket",
                column: "submitter_student_id",
                filter: "([submitter_student_id] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackTicket_TeacherId",
                table: "FeedbackTicket",
                column: "submitter_teacher_id",
                filter: "([submitter_teacher_id] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_Lesson_ModuleId",
                table: "Lesson",
                column: "module_id");

            migrationBuilder.CreateIndex(
                name: "IX_LessonProgress_LessonId",
                table: "LessonProgress",
                column: "lesson_id");

            migrationBuilder.CreateIndex(
                name: "UQ_LessonProgress_Student_Lesson",
                table: "LessonProgress",
                columns: new[] { "student_id", "lesson_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MCQ_QuizLessonId",
                table: "MCQ",
                column: "quiz_lesson_id");

            migrationBuilder.CreateIndex(
                name: "IX_MCQ_QuizModuleId",
                table: "MCQ",
                column: "quiz_module_id");

            migrationBuilder.CreateIndex(
                name: "IX_Modules_CourseId",
                table: "Modules",
                column: "course_id");

            migrationBuilder.CreateIndex(
                name: "IX_Monitorship_StudentId",
                table: "Monitorship",
                column: "student_id");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_CourseId",
                table: "PaymentTransaction",
                column: "course_id");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_StudentId",
                table: "PaymentTransaction",
                column: "student_id");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_TeacherId",
                table: "PaymentTransaction",
                column: "teacher_id");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionWritten_QuizLessonId",
                table: "QuestionWritten",
                column: "quiz_lesson_id");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionWritten_QuizModuleId",
                table: "QuestionWritten",
                column: "quiz_module_id");

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempt_QuizLessonId",
                table: "QuizAttempt",
                column: "quiz_lesson_id",
                filter: "([quiz_lesson_id] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempt_QuizModuleId",
                table: "QuizAttempt",
                column: "quiz_module_id",
                filter: "([quiz_module_id] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempt_StudentId",
                table: "QuizAttempt",
                column: "student_id");

            migrationBuilder.CreateIndex(
                name: "UX_QuizAttempt_Lesson",
                table: "QuizAttempt",
                columns: new[] { "student_id", "quiz_lesson_id", "attempt_number" },
                unique: true,
                filter: "([quiz_lesson_id] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "UX_QuizAttempt_Module",
                table: "QuizAttempt",
                columns: new[] { "student_id", "quiz_module_id", "attempt_number" },
                unique: true,
                filter: "([quiz_module_id] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_QuizLesson_LessonId",
                table: "QuizLesson",
                column: "lesson_id");

            migrationBuilder.CreateIndex(
                name: "UQ_QuizModule_Per_Module",
                table: "QuizModule",
                column: "module_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_GuardianId",
                table: "Students",
                column: "guardian_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssignmentSubmission");

            migrationBuilder.DropTable(
                name: "Choices");

            migrationBuilder.DropTable(
                name: "Course_TA");

            migrationBuilder.DropTable(
                name: "CourseReview");

            migrationBuilder.DropTable(
                name: "Enrollment");

            migrationBuilder.DropTable(
                name: "FeedbackTicket");

            migrationBuilder.DropTable(
                name: "LessonProgress");

            migrationBuilder.DropTable(
                name: "Monitorship");

            migrationBuilder.DropTable(
                name: "PaymentTransaction");

            migrationBuilder.DropTable(
                name: "QuestionWritten");

            migrationBuilder.DropTable(
                name: "QuizAttempt");

            migrationBuilder.DropTable(
                name: "Assignment");

            migrationBuilder.DropTable(
                name: "MCQ");

            migrationBuilder.DropTable(
                name: "TeachingAssistant");

            migrationBuilder.DropTable(
                name: "Admin");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "QuizLesson");

            migrationBuilder.DropTable(
                name: "QuizModule");

            migrationBuilder.DropTable(
                name: "Guardian");

            migrationBuilder.DropTable(
                name: "Lesson");

            migrationBuilder.DropTable(
                name: "Modules");

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "Teachers");
        }
    }
}
