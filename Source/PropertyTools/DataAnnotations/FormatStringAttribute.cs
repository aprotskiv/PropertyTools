// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FormatStringAttribute.cs" company="PropertyTools">
//   Copyright (c) 2014 PropertyTools contributors
// </copyright>
// <summary>
//   Specifies a format string.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace PropertyTools.DataAnnotations
{
	using System;

	/// <summary>
	/// Specifies a format string.
	/// </summary>
	[AttributeUsage(AttributeTargets.Property)]
	public class FormatStringAttribute : Attribute, IFormatStringSettings
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="FormatStringAttribute" /> class.
		/// </summary>
		/// <param name="fs">The format string.</param>
		public FormatStringAttribute(string fs, bool applyInEditor = ApplyInEditorDefaultValue)
		{
			this.Format = fs;
			this.ApplyInEditor = applyInEditor;
		}

		/// <summary>
		/// Gets or sets the format string.
		/// </summary>
		/// <value>The format string.</value>
		public string Format { get; set; }


		/// <summary>
		/// Gets or sets a value indicating whether should be applied in editor
		/// (PropertyGrid / Cell edit control).
		/// </summary>
		public bool ApplyInEditor { get; set; }

		public const bool ApplyInEditorDefaultValue = true;
	}

	public interface IFormatStringSettings
	{
		/// <summary>
		/// Gets the format string.
		/// </summary>
		/// <value>The format string.</value>
		string Format { get; }

		/// <summary>
		/// Gets a value indicating whether should be applied in editor
		/// (PropertyGrid / Cell edit control).
		/// </summary>
		bool ApplyInEditor { get; }
	}

	public struct FormatStringSettings : IFormatStringSettings
	{
		public FormatStringSettings(string formatString, bool formatStringInEditor = FormatStringAttribute.ApplyInEditorDefaultValue)
		{
			Format = formatString;
			ApplyInEditor = formatStringInEditor;
		}

		/// <summary>
		/// Gets or sets the format string.
		/// </summary>
		/// <value>The format string.</value>
		public string Format { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether should be applied in editor
		/// (PropertyGrid / Cell edit control).
		/// </summary>
		public bool ApplyInEditor { get; set; }
	}
}