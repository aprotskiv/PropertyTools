// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CachePropertyAttribute.cs" company="PropertyTools">
//   Copyright (c) 2026 PropertyTools contributors
// </copyright>
// <summary>
//   Specifies the name of a property that is used to store preloaded image or other content (stream) loaded by control itself.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace PropertyTools.DataAnnotations
{
    using System;

	/// <summary>
	/// Specifies the name of a property that is used to store preloaded image or other content (stream) loaded by control itself.
	/// </summary>
	[AttributeUsage(AttributeTargets.Property)]
	public class CachePropertyAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="CachePropertyAttribute" /> class.
		/// </summary>
		/// <param name="propertyName">Name of the property that is used to store preloaded image or other content.</param>
		public CachePropertyAttribute(string propertyName)
		{
			this.PropertyName = propertyName;
		}

		/// <summary>
		/// Gets or sets the name of the property.
		/// </summary>
		/// <value>The name of the property.</value>
		public string PropertyName { get; set; }
	}
}