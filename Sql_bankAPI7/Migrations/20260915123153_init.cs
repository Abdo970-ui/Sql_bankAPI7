using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sql_bankAPI7.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbl_Transactions",
                columns: table => new
                {
                    TR_ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TR_Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TR_Amt = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TR_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AC_ID = table.Column<long>(type: "bigint", nullable: false),
                    TR_CrDrType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Ref_TranACC = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsMailSend = table.Column<int>(type: "int", nullable: false),
                    IsPdfGen = table.Column<int>(type: "int", nullable: false),
                    IsTranType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Transactions", x => x.TR_ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_Transactions");
        }
    }
}
