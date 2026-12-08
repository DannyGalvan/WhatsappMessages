using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WhatsappSendMessages.Migrations
{
    /// <inheritdoc />
    public partial class AddFlowResponses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FlowResponses",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MessageId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContextMessageId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MessagesTemplateId = table.Column<long>(type: "bigint", nullable: true),
                    FlowToken = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    WaId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ContactName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ResponseJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReceivedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FlowResponses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FlowResponses_MessagesTemplate_MessagesTemplateId",
                        column: x => x.MessagesTemplateId,
                        principalTable: "MessagesTemplate",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "FlowResponseAnswers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FlowResponseId = table.Column<long>(type: "bigint", nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FlowResponseAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FlowResponseAnswers_FlowResponses_FlowResponseId",
                        column: x => x.FlowResponseId,
                        principalTable: "FlowResponses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FlowResponseAnswers_FlowResponseId",
                table: "FlowResponseAnswers",
                column: "FlowResponseId");

            migrationBuilder.CreateIndex(
                name: "IX_FlowResponses_FlowToken",
                table: "FlowResponses",
                column: "FlowToken");

            migrationBuilder.CreateIndex(
                name: "IX_FlowResponses_MessageId",
                table: "FlowResponses",
                column: "MessageId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FlowResponses_MessagesTemplateId",
                table: "FlowResponses",
                column: "MessagesTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_FlowResponses_WaId",
                table: "FlowResponses",
                column: "WaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FlowResponseAnswers");

            migrationBuilder.DropTable(
                name: "FlowResponses");
        }
    }
}
