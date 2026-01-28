using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoReinscripcionAPI.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CARRERA",
                columns: table => new
                {
                    id_carrera = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    clave_carrera = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nombre_carrera = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    duracion_semestres = table.Column<int>(type: "int", nullable: false),
                    modalidad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    departamento = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CARRERA", x => x.id_carrera);
                });

            migrationBuilder.CreateTable(
                name: "ALUMNO",
                columns: table => new
                {
                    id_alumno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    matricula = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    apellido_paterno = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    apellido_materno = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    fecha_nacimiento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    direccion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    id_carrera = table.Column<int>(type: "int", nullable: false),
                    semestre_actual = table.Column<int>(type: "int", nullable: false),
                    promedio_general = table.Column<double>(type: "float", nullable: false),
                    fecha_ingreso = table.Column<DateTime>(type: "datetime2", nullable: false),
                    estatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    id_tutor = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ALUMNO", x => x.id_alumno);
                    table.ForeignKey(
                        name: "FK_ALUMNO_CARRERA_id_carrera",
                        column: x => x.id_carrera,
                        principalTable: "CARRERA",
                        principalColumn: "id_carrera",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ALUMNO_id_carrera",
                table: "ALUMNO",
                column: "id_carrera");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ALUMNO");

            migrationBuilder.DropTable(
                name: "CARRERA");
        }
    }
}
