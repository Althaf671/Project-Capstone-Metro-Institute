using System;
using System.Collections.Generic;
using System.Net;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Handcraft.Api.Infrastructures.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "invoice_number_seq");

            migrationBuilder.CreateSequence<int>(
                name: "ticket_code_seq");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    PreferredCulture = table.Column<string>(type: "text", nullable: true),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "audit_log",
                columns: table => new
                {
                    audit_log_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    actor_user_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    entity_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    entity_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: true),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ip_address = table.Column<IPAddress>(type: "inet", nullable: true),
                    occurred_on = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_audit_log", x => x.audit_log_id);
                });

            migrationBuilder.CreateTable(
                name: "inquiry",
                columns: table => new
                {
                    inquiry_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    customer_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    phone_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    message = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    preferred_date = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    source = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    status = table.Column<string>(type: "character varying(75)", maxLength: 75, nullable: false),
                    inquiry_payment_proof_public_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    inquiry_payment_proof_url = table.Column<string>(type: "character varying(2056)", maxLength: 2056, nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inquiry", x => x.inquiry_id);
                });

            migrationBuilder.CreateTable(
                name: "outbox_message",
                columns: table => new
                {
                    outbox_message_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    type = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    payload = table.Column<string>(type: "jsonb", nullable: false),
                    occurred_on = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    processed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    attempts = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    error = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_outbox_message", x => x.outbox_message_id);
                });

            migrationBuilder.CreateTable(
                name: "pending_file_deletion",
                columns: table => new
                {
                    pending_file_deletion_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    public_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    marked_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    scheduled_delete_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    retry_count = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    last_error = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pending_file_deletion", x => x.pending_file_deletion_id);
                });

            migrationBuilder.CreateTable(
                name: "portfolio_category",
                columns: table => new
                {
                    gallery_category_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    slug = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    portfolio_category_image_public_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    portfolio_category_image_url = table.Column<string>(type: "character varying(2056)", maxLength: 2056, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_portfolio_category", x => x.gallery_category_id);
                });

            migrationBuilder.CreateTable(
                name: "studio_service",
                columns: table => new
                {
                    studio_service_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    slug = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    studio_service_image_public_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    studio_service_image_url = table.Column<string>(type: "character varying(2056)", maxLength: 2056, nullable: false),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    requires_schedule = table.Column<bool>(type: "boolean", nullable: false),
                    display_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_studio_service", x => x.studio_service_id);
                });

            migrationBuilder.CreateTable(
                name: "visitor",
                columns: table => new
                {
                    visitor_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    first_visited_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    last_visited_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_visitor", x => x.visitor_id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "notification",
                columns: table => new
                {
                    notification_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    content = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    type = table.Column<string>(type: "character varying(75)", maxLength: 75, nullable: false),
                    status = table.Column<string>(type: "character varying(75)", maxLength: 75, nullable: false),
                    ActionUrl = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    user_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notification", x => x.notification_id);
                    table.ForeignKey(
                        name: "FK_notification_AspNetUsers_user_id",
                        column: x => x.user_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "invoice",
                columns: table => new
                {
                    invoice_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    invoice_number = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('invoice_number_seq')"),
                    inquiry_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    customer_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    customer_email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    customer_phone_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    preferred_date = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    invoice_total_amount_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    invoice_total_amount_currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    invoice_payment_proof_public_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    invoice_payment_proof_url = table.Column<string>(type: "character varying(2056)", maxLength: 2056, nullable: false),
                    issued_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invoice", x => x.invoice_id);
                    table.ForeignKey(
                        name: "FK_invoice_inquiry_inquiry_id",
                        column: x => x.inquiry_id,
                        principalTable: "inquiry",
                        principalColumn: "inquiry_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ticket",
                columns: table => new
                {
                    ticket_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    ticket_code = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('ticket_code_seq')"),
                    customer_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    customer_phone_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    customer_email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    inquiry_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: true),
                    subject = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    category = table.Column<string>(type: "character varying(75)", maxLength: 75, nullable: false),
                    status = table.Column<string>(type: "character varying(75)", maxLength: 75, nullable: false),
                    priority = table.Column<string>(type: "character varying(75)", maxLength: 75, nullable: false),
                    resolution_note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    handled_by_user_id = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    resolved_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket", x => x.ticket_id);
                    table.ForeignKey(
                        name: "FK_ticket_AspNetUsers_handled_by_user_id",
                        column: x => x.handled_by_user_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ticket_inquiry_inquiry_id",
                        column: x => x.inquiry_id,
                        principalTable: "inquiry",
                        principalColumn: "inquiry_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "portfolio_item",
                columns: table => new
                {
                    portfolio_item_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    slug = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    portfolio_item_image_public_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    portfolio_item_image_url = table.Column<string>(type: "character varying(2056)", maxLength: 2056, nullable: false),
                    is_published = table.Column<bool>(type: "boolean", nullable: false),
                    display_order = table.Column<int>(type: "integer", nullable: false),
                    view_count = table.Column<int>(type: "integer", nullable: false),
                    gallery_category_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_portfolio_item", x => x.portfolio_item_id);
                    table.ForeignKey(
                        name: "FK_portfolio_item_portfolio_category_gallery_category_id",
                        column: x => x.gallery_category_id,
                        principalTable: "portfolio_category",
                        principalColumn: "gallery_category_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "studio_package",
                columns: table => new
                {
                    studio_package_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    slug = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    studio_package_image_public_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    studio_package_image_url = table.Column<string>(type: "character varying(2056)", maxLength: 2056, nullable: false),
                    studio_package_price_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    studio_package_price_currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    duration_in_minutes = table.Column<int>(type: "integer", nullable: true),
                    max_participant = table.Column<int>(type: "integer", nullable: true),
                    inclusions = table.Column<List<string>>(type: "text[]", nullable: false),
                    display_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    opened_count = table.Column<int>(type: "integer", nullable: false),
                    studio_service_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_studio_package", x => x.studio_package_id);
                    table.ForeignKey(
                        name: "FK_studio_package_studio_service_studio_service_id",
                        column: x => x.studio_service_id,
                        principalTable: "studio_service",
                        principalColumn: "studio_service_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "conversation_archive",
                columns: table => new
                {
                    conversation_archive_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    file_name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    conversation_archive_file_public_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    conversation_archive_file_url = table.Column<string>(type: "character varying(2056)", maxLength: 2056, nullable: false),
                    format = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    content_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    file_size = table.Column<long>(type: "bigint", nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    source = table.Column<string>(type: "character varying(75)", maxLength: 75, nullable: false),
                    ticket_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversation_archive", x => x.conversation_archive_id);
                    table.ForeignKey(
                        name: "FK_conversation_archive_ticket_ticket_id",
                        column: x => x.ticket_id,
                        principalTable: "ticket",
                        principalColumn: "ticket_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "inquiry_item",
                columns: table => new
                {
                    inquiry_item_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    inquiry_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    studio_package_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    quantity = table.Column<int>(type: "integer", nullable: false),
                    notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inquiry_item", x => x.inquiry_item_id);
                    table.ForeignKey(
                        name: "FK_inquiry_item_inquiry_inquiry_id",
                        column: x => x.inquiry_id,
                        principalTable: "inquiry",
                        principalColumn: "inquiry_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_inquiry_item_studio_package_studio_package_id",
                        column: x => x.studio_package_id,
                        principalTable: "studio_package",
                        principalColumn: "studio_package_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "invoice_item",
                columns: table => new
                {
                    invoice_item_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    invoice_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    studio_package_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: true),
                    service_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    package_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    invoice_item_unit_price_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    invoice_item_unit_price_currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    quantity = table.Column<int>(type: "integer", nullable: false),
                    duration_in_minutes = table.Column<int>(type: "integer", nullable: true),
                    invoice_item_subtotal_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    invoice_item_subtotal_currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invoice_item", x => x.invoice_item_id);
                    table.ForeignKey(
                        name: "FK_invoice_item_invoice_invoice_id",
                        column: x => x.invoice_id,
                        principalTable: "invoice",
                        principalColumn: "invoice_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_invoice_item_studio_package_studio_package_id",
                        column: x => x.studio_package_id,
                        principalTable: "studio_package",
                        principalColumn: "studio_package_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_audit_log_actor_user_id_occurred_on",
                table: "audit_log",
                columns: new[] { "actor_user_id", "occurred_on" });

            migrationBuilder.CreateIndex(
                name: "IX_audit_log_entity_type_entity_id",
                table: "audit_log",
                columns: new[] { "entity_type", "entity_id" });

            migrationBuilder.CreateIndex(
                name: "IX_audit_log_occurred_on",
                table: "audit_log",
                column: "occurred_on");

            migrationBuilder.CreateIndex(
                name: "IX_conversation_archive_ticket_id",
                table: "conversation_archive",
                column: "ticket_id");

            migrationBuilder.CreateIndex(
                name: "IX_inquiry_item_inquiry_id",
                table: "inquiry_item",
                column: "inquiry_id");

            migrationBuilder.CreateIndex(
                name: "IX_inquiry_item_studio_package_id",
                table: "inquiry_item",
                column: "studio_package_id");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_inquiry_id",
                table: "invoice",
                column: "inquiry_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_invoice_invoice_number",
                table: "invoice",
                column: "invoice_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_invoice_issued_at",
                table: "invoice",
                column: "issued_at");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_item_invoice_id",
                table: "invoice_item",
                column: "invoice_id");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_item_studio_package_id",
                table: "invoice_item",
                column: "studio_package_id");

            migrationBuilder.CreateIndex(
                name: "IX_notification_user_id_notification_id",
                table: "notification",
                columns: new[] { "user_id", "notification_id" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_outbox_message_occurred_on",
                table: "outbox_message",
                column: "occurred_on",
                filter: "\"processed_at\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_outbox_message_processed_at",
                table: "outbox_message",
                column: "processed_at");

            migrationBuilder.CreateIndex(
                name: "IX_pending_file_deletion_public_id",
                table: "pending_file_deletion",
                column: "public_id");

            migrationBuilder.CreateIndex(
                name: "IX_pending_file_deletion_scheduled_delete_at",
                table: "pending_file_deletion",
                column: "scheduled_delete_at");

            migrationBuilder.CreateIndex(
                name: "IX_portfolio_category_name",
                table: "portfolio_category",
                column: "name",
                unique: true,
                filter: "\"is_deleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_portfolio_category_slug",
                table: "portfolio_category",
                column: "slug",
                unique: true,
                filter: "\"is_deleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_portfolio_item_gallery_category_id",
                table: "portfolio_item",
                column: "gallery_category_id",
                filter: "\"is_deleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_portfolio_item_slug",
                table: "portfolio_item",
                column: "slug",
                unique: true,
                filter: "\"is_deleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_studio_package_slug",
                table: "studio_package",
                column: "slug",
                unique: true,
                filter: "\"is_deleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_studio_package_studio_service_id",
                table: "studio_package",
                column: "studio_service_id",
                filter: "\"is_deleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_studio_service_name",
                table: "studio_service",
                column: "name",
                unique: true,
                filter: "\"is_deleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_studio_service_slug",
                table: "studio_service",
                column: "slug",
                unique: true,
                filter: "\"is_deleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_created_at",
                table: "ticket",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_handled_by_user_id",
                table: "ticket",
                column: "handled_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_inquiry_id",
                table: "ticket",
                column: "inquiry_id");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_status",
                table: "ticket",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_ticket_code",
                table: "ticket",
                column: "ticket_code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "audit_log");

            migrationBuilder.DropTable(
                name: "conversation_archive");

            migrationBuilder.DropTable(
                name: "inquiry_item");

            migrationBuilder.DropTable(
                name: "invoice_item");

            migrationBuilder.DropTable(
                name: "notification");

            migrationBuilder.DropTable(
                name: "outbox_message");

            migrationBuilder.DropTable(
                name: "pending_file_deletion");

            migrationBuilder.DropTable(
                name: "portfolio_item");

            migrationBuilder.DropTable(
                name: "visitor");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "ticket");

            migrationBuilder.DropTable(
                name: "invoice");

            migrationBuilder.DropTable(
                name: "studio_package");

            migrationBuilder.DropTable(
                name: "portfolio_category");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "inquiry");

            migrationBuilder.DropTable(
                name: "studio_service");

            migrationBuilder.DropSequence(
                name: "invoice_number_seq");

            migrationBuilder.DropSequence(
                name: "ticket_code_seq");
        }
    }
}
