using System;

namespace HtmlDocNet.Models
{
    /// <summary>
    /// Represents a custom page size with width and height dimensions.
    /// </summary>
    public class CustomPageSize
    {
        /// <summary>
        /// Gets or sets the page width.
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// Gets or sets the page height.
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// Gets or sets the unit of measurement (in, cm, mm, or pt).
        /// Default is "in" (inches).
        /// </summary>
        public string Unit { get; set; }

        /// <summary>
        /// Initializes a new instance of the CustomPageSize class.
        /// </summary>
        /// <param name="width">The page width.</param>
        /// <param name="height">The page height.</param>
        /// <param name="unit">The unit of measurement. Default is inches.</param>
        public CustomPageSize(double width, double height, string unit = "in")
        {
            if (width <= 0)
                throw new ArgumentException("Width must be greater than zero.", nameof(width));
            if (height <= 0)
                throw new ArgumentException("Height must be greater than zero.", nameof(height));
            if (string.IsNullOrWhiteSpace(unit))
                throw new ArgumentException("Unit cannot be null or empty.", nameof(unit));

            Width = width;
            Height = height;
            Unit = unit;
        }

        /// <summary>
        /// Returns the page size in the format expected by HTMLDOC command-line.
        /// </summary>
        /// <returns>A string in the format "WIDTHxHEIGHTunit" (e.g., "8.5x11in").</returns>
        public override string ToString()
        {
            return $"{Width}x{Height}{Unit}";
        }
    }
}
