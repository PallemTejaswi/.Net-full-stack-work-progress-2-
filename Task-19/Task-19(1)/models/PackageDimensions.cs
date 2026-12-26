
using System;
using CourierManagement.Interfaces;

namespace CourierManagement.Models
{
    // Struct implementing IMeasurable
    public struct PackageDimensions : IMeasurable
    {
        // Properties
        public double Length { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }

        // Parameterized Constructor
        public PackageDimensions(double length, double width, double height)
        {
            Length = length;
            Width = width;
            Height = height;
        }

        // Calculate Volume
        public double CalculateVolume()
        {
            return Length * Width * Height;
        }

        // Calculate Volumetric Weight
        public double CalculateVolumetricWeight()
        {
            return CalculateVolume() / 5000;
        }

        // Display Dimensions
        public void DisplayDimensions()
        {
            Console.WriteLine("Length : " + Length + " cm");
            Console.WriteLine("Width  : " + Width + " cm");
            Console.WriteLine("Height : " + Height + " cm");

            Console.WriteLine("Volume : " + CalculateVolume() + " cm3");

            Console.WriteLine("Volumetric Weight : "
                + CalculateVolumetricWeight() + " kg");
        }
    }
}
