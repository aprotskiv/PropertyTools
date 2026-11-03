// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataGridRowHeaderWidthMaximumDIPAttribute.cs" company="PropertyTools">
//   Copyright (c) 2026 PropertyTools contributors
// </copyright>
// <summary>
//   Specifies the maximum width of the DataGrid Row headers in DIPs.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace PropertyTools.DataAnnotations
{
	using System;

	/// <summary>
	/// Specifies the maximum width of the DataGrid Row headers in DIPs.
	/// </summary>
	[AttributeUsage(AttributeTargets.Property)]
	public class DataGridRowHeaderWidthMaximumDIPAttribute : AbstractAttribute
	{
		public DataGridRowHeaderWidthMaximumDIPAttribute()
		{
		}

		public DataGridRowHeaderWidthMaximumDIPAttribute(double? DIPs)
		{
			this.DIPs = DIPs;
		}

		/// <summary>
		/// Gets or sets 
		/// </summary>
		/// <value>The maximum width of the row headers in DIPs.</value>.
		public double? DIPs { get; set; }
	}
}