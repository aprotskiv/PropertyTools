// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DefaultSortDirectionAttribute.cs" company="PropertyTools">
//   Copyright (c) 2026 PropertyTools contributors
// </copyright>
// <summary>
//   Specifies the property default column sort direction.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace PropertyTools.DataAnnotations
{
    using System;
	using System.ComponentModel;

	/// <summary>
	/// Specifies the property default column sort direction.
	/// </summary>
	/// <remarks>The sort direction is used to sort item in data grid.</remarks>
	[AttributeUsage(AttributeTargets.Property)]
	public class SortDirectionAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="SortDirectionAttribute" /> class.
		/// </summary>
		/// <param name="sortDirection">Sort direction.</param>
		public SortDirectionAttribute(ListSortDirection sortDirection)
		{
			this.DefaultSortDirection = sortDirection;
		}

		/// <summary>
		/// Gets or sets the default column sort direction.
		/// </summary>
		/// <value>The default column sort direction.</value>
		public ListSortDirection? DefaultSortDirection { get; set; }
	}
}