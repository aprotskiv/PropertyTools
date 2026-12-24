// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DateTimeKindAttribute.cs" company="PropertyTools">
//   Copyright (c) 2026 PropertyTools contributors
// </copyright>
// <summary>
//   Specifies the display and original DateTimeKind for the property of DateTime/DateTimeOffset type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace PropertyTools.DataAnnotations
{
	using System;

	/// <summary>
	/// Specifies the display and original DateTimeKind for the property of DateTime/DateTimeOffset type.
	/// </summary>	
	[AttributeUsage(AttributeTargets.Property)]
	public class DateTimeKindAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="DateTimeKindAttribute" /> class.
		/// </summary>
		/// <param name="display">The display DateTimeKind.</param>
		public DateTimeKindAttribute(DateTimeKind display)
		{
			this.DisplayKind = display;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="DateTimeKindAttribute" /> class.
		/// </summary>
		/// <param name="display">The display DateTimeKind.</param>
		/// <param name="original">The original DateTimeKind of property.</param>
		public DateTimeKindAttribute(DateTimeKind display, DateTimeKind original)
		{
			this.DisplayKind = display;
			this.OriginalKind = original;
		}

		/// <summary>
		/// Gets or sets the DateTimeKind used to display DateTime/DateTimeOffset in control.
		/// </summary>
		/// <value>The DateTimeKind used to display DateTime/DateTimeOffset in control.</value>
		public DateTimeKind DisplayKind { get; set; }

		/// <summary>
		/// Gets or sets the original DateTimeKind of property.
		/// </summary>
		/// <value>The DateTimeKind used in binding Converter.ConvertBack method.</value>
		public DateTimeKind? OriginalKind { get; set; }
	}

	/// <summary>
	/// Specifies the display and original DateTimeKind for the property of DateTime/DateTimeOffset type.
	/// </summary>
	public struct PropertyDateTimeKinds
	{
		public PropertyDateTimeKinds(DateTimeKind displayKind, DateTimeKind? originalKind)
		{
			DisplayKind = displayKind;
			OriginalKind = originalKind;
		}

		/// <summary>
		/// Gets or sets the DateTimeKind used to display DateTime/DateTimeOffset in control.
		/// </summary>
		/// <value>The DateTimeKind used to display DateTime/DateTimeOffset in control.</value>
		public DateTimeKind DisplayKind { get; set; }

		/// <summary>
		/// Gets or sets the original DateTimeKind of property.
		/// </summary>
		/// <value>The DateTimeKind used in binding Converter.ConvertBack method.</value>
		public DateTimeKind? OriginalKind { get; set; }
	}
}