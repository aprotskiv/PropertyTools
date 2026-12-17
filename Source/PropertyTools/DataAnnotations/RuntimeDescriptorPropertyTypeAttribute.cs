// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RuntimeDescriptorPropertyTypeAttribute.cs" company="PropertyTools">
//   Copyright (c) 2026 PropertyTools contributors
// </copyright>
// <summary>
//   Specifies a type which will override PropertyDescriptor.PropertyType at runtime.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace PropertyTools.DataAnnotations
{
    using System;

	/// <summary>
	/// Specifies a type which will override PropertyDescriptor.PropertyType at runtime.
	/// </summary>
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class RuntimeDescriptorPropertyTypeAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="RuntimeDescriptorPropertyTypeAttribute" /> class.
		/// </summary>
		/// <param name="converterType">Runtime type to override the PropertyDescriptor.PropertyType.</param>
		public RuntimeDescriptorPropertyTypeAttribute(Type runtimeDescriptorPropertyType)
		{
			this.RuntimeDescriptorPropertyType = runtimeDescriptorPropertyType;
		}

		/// <summary>
		/// Gets or sets the runtime type to override the PropertyDescriptor.PropertyType.
		/// </summary>
		/// <value>Runtime type to override the PropertyDescriptor.PropertyType.</value>
		public Type RuntimeDescriptorPropertyType { get; set; }
	}
}