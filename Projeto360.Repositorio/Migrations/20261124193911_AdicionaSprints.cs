using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Projeto360.Repositorio.Migrations
{
    public partial class AdicionaSprints : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SprintID",
                table: "Tarefas",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Sprints",
                columns: table => new
                {
                    SprintID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Objetivo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DataInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataFim = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sprints", x => x.SprintID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tarefas_SprintID",
                table: "Tarefas",
                column: "SprintID");

            migrationBuilder.AddForeignKey(
                name: "FK_Tarefas_Sprints_SprintID",
                table: "Tarefas",
                column: "SprintID",
                principalTable: "Sprints",
                principalColumn: "SprintID",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tarefas_Sprints_SprintID",
                table: "Tarefas");

            migrationBuilder.DropTable(
                name: "Sprints");

            migrationBuilder.DropIndex(
                name: "IX_Tarefas_SprintID",
                table: "Tarefas");

            migrationBuilder.DropColumn(
                name: "SprintID",
                table: "Tarefas");
        }
    }
}
