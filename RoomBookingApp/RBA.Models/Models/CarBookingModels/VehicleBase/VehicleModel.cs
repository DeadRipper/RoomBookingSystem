using RBA.Models.Models.CarBookingModels.VehicleBase.VehicleInsurance;
using System;
using System.Collections.Generic;
using System.Text;

namespace RBA.Models.Models.CarBookingModels.VehicleBase
{
    public class VehicleModel
    {
        public int Id { get; set; }
        public string? Model { get; set; }
        public int Year { get; set; }
        public string? Color { get; set; }
        public string? LicensePlate { get; set; }
        public string? VIN { get; set; }
        public string? EngineType { get; set; }
        public string? TransmissionType { get; set; }
        public string? FuelType { get; set; }
        public int Mileage { get; set; }
        public string? RegistrationState { get; set; }
        public DateTime RegistrationExpirationDate { get; set; }
        public VehicleInsuranceModel? Insurance { get; set; }
    }
}