using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.Models.Models.CarBookingModels.VehicleBase.VehicleInsurance
{
    public class VehicleInsuranceModel
    {
        public int Id { get; set; }
        public string? InsuranceProvider { get; set; }
        public string? InsurancePolicyNumber { get; set; }
        public DateTime InsuranceExpirationDate { get; set; }
        public string? InsuranceCoverageDetails { get; set; }
        public string? InsuranceContactNumber { get; set; }
        public string? InsuranceEmail { get; set; }
        public string? InsuranceAddress { get; set; }
        public string? InsuranceCity { get; set; }
        public string? InsuranceState { get; set; }
        public string? InsuranceZipCode { get; set; }
        public string? InsuranceCountry { get; set; }
        public string? InsuranceNotes { get; set; }
        public string? InsuranceStatus { get; set; }
    }
}