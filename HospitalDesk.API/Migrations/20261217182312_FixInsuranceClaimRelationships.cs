using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalDesk.API.Migrations
{
    /// <inheritdoc />
    public partial class FixInsuranceClaimRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InsuranceClaims_Admissions_AdmissionId",
                table: "InsuranceClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_InsuranceClaims_InsurancePolicies_InsurancePolicyId",
                table: "InsuranceClaims");

            migrationBuilder.AddForeignKey(
                name: "FK_InsuranceClaims_Admissions_AdmissionId",
                table: "InsuranceClaims",
                column: "AdmissionId",
                principalTable: "Admissions",
                principalColumn: "AdmissionId");

            migrationBuilder.AddForeignKey(
                name: "FK_InsuranceClaims_InsurancePolicies_InsurancePolicyId",
                table: "InsuranceClaims",
                column: "InsurancePolicyId",
                principalTable: "InsurancePolicies",
                principalColumn: "InsurancePolicyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InsuranceClaims_Admissions_AdmissionId",
                table: "InsuranceClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_InsuranceClaims_InsurancePolicies_InsurancePolicyId",
                table: "InsuranceClaims");

            migrationBuilder.AddForeignKey(
                name: "FK_InsuranceClaims_Admissions_AdmissionId",
                table: "InsuranceClaims",
                column: "AdmissionId",
                principalTable: "Admissions",
                principalColumn: "AdmissionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InsuranceClaims_InsurancePolicies_InsurancePolicyId",
                table: "InsuranceClaims",
                column: "InsurancePolicyId",
                principalTable: "InsurancePolicies",
                principalColumn: "InsurancePolicyId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
