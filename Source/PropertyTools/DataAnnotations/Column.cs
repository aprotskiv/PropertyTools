// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Column.cs" company="PropertyTools">
//   Copyright (c) 2014 PropertyTools contributors
// </copyright>
// <summary>
//   Specifies the name of a property that provides columns for a data grid.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PropertyTools.DataAnnotations
{
	/// <summary>
	/// Defines a column for displaying an item collection. Typically used with <see cref="ColumnsPropertyAttribute"/>.
	/// </summary>
	public class Column : IColumnSelectorDefinition
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="Column" /> class.
		/// </summary>
		/// <param name="propertyName">Name of the property.</param>
		public Column(string propertyName)
		{
			this.PropertyName = propertyName;
			this.Width = "Auto";
			this.Alignment = 'C';
			this.IsReadOnly = false;
			this.IsSortable = true;
			this.DataTypes = new List<DataType>();
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="Column" /> class.
		/// </summary>
		/// <param name="propertyName">Name of the property.</param>
		/// <param name="header">The header.</param>
		/// <param name="itemsSourcePropertyName">Name of the item source property.</param>
		public Column(string propertyName, string header, string itemsSourcePropertyName = null)
			: this(propertyName)
		{
			this.Header = header;
			this.ItemsSourcePropertyName = itemsSourcePropertyName;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="Column" /> class.
		/// </summary>
		/// <param name="propertyName">The property name.</param>
		/// <param name="header">The header.</param>
		/// <param name="formatString">The format string.</param>
		/// <param name="width">The width.</param>
		/// <param name="alignment">The alignment.</param>
		/// <param name="isReadOnly">The columns is read only if set to <c>true</c>.</param>
		/// <param name="itemsSourcePropertyName">Name of the items source property.</param>
		/// <param name="isSortable">The column is sortable if set to <c>true</c>.<para/> 
		/// In order to be sortable the column property's type must implement <see cref="System.IComparable"/>
		/// </param>
		public Column(
			string propertyName,
			string header,
			string formatString,
			string width = "Auto",
			char alignment = 'C',
			bool isReadOnly = false,
			string itemsSourcePropertyName = null,
			bool isSortable = true,
            bool autoUpdateText = false)
			: this(propertyName, header, itemsSourcePropertyName)
		{
			this.FormatString = new FormatStringSettings(formatString);
			this.Width = width;
			this.Alignment = alignment;
			this.IsReadOnly = isReadOnly;
			this.IsSortable = isSortable;
			this.AutoUpdateText = autoUpdateText;
		}

		/// <summary>
		/// Gets or sets the alignment (L, R, C or S).
		/// </summary>
		/// <value>The alignment.</value>
		public char Alignment { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether the column values are read only (overriding default binding mode).
		/// </summary>
		/// <value><c>true</c> if the column is read only; otherwise, <c>false</c>.</value>
		/// <remarks>If this property is set to <c>true</c>, the binding mode will be one-way also for properties with setters.</remarks>
		public bool IsReadOnly { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether the column can be included into DataGrid sorting rules.
		/// </summary>
		/// <remarks>
		/// In order to be sortable the column property's type must implement <see cref="System.IComparable"/>
		/// </remarks>
		/// <value><c>true</c> if the column is sortable; otherwise, <c>false</c>.</value>
		public bool IsSortable { get; set; }

		/// <summary>
		/// Gets or sets the index of the column.
		/// </summary>
		/// <value>The index of the column.</value>
		public int ColumnIndex { get; set; }

		/// <summary>
		/// Gets or sets the format string settings.
		/// </summary>
		/// <value>The format string settings.</value>
		public FormatStringSettings FormatString { get; set; }

		/// <summary>
		/// Gets or sets the header.
		/// </summary>
		/// <value>The header.</value>
		public string Header { get; set; }

		/// <summary>
		/// Gets or sets the name of the property.
		/// </summary>
		/// <value>The name of the property.</value>
		public string PropertyName { get; set; }

		/// <summary>
		/// Gets or sets the name of the items source property (ColumnsProperty owner instance)
		/// </summary>
		/// <value>The name of the item source property (ColumnsProperty owner context).</value>
		public string ItemsSourcePropertyName { get; set; }

		/// <summary>
		/// Gets or sets the width ("Auto", "0.5*" etc. are ok).
		/// </summary>
		/// <value>The width.</value>
		public string Width { get; set; }

		/// <inheritdoc/>
		public string ItemsSourceProperty_DataGridItem { get; set; }

		/// <inheritdoc/>
		public IEnumerable ItemsSource { get; set; }

		/// <inheritdoc/>
		public string DisplayMemberPath { get; set; }

		/// <inheritdoc/>
		public string SelectedValuePath { get; set; }

		/// <inheritdoc/>
		public bool DisplayTextForNullItem { get; set; }

		public SelectorStyle SelectorStyle { get; set; }

		public SelectorMode SelectorMode { get; set; }

		/// <summary>
		/// Specifies that the text binding should be triggered at every change.
		/// </summary>
		public bool AutoUpdateText { get; set; }

		/// <summary>
		/// Gets the data types.
		/// </summary>
		/// <value>The data types.</value>
		public List<DataType> DataTypes { get; private set; }

		/// <summary>
		/// Gets or sets the default column sort direction.
		/// </summary>
		/// <value>The default column sort direction.</value>
		public ListSortDirection? DefaultSortDirection { get; set; }

		/// <summary>
		/// Gets or sets the name of a property that determines the state of the cell.
		/// </summary>
		/// <value>
		/// The name of the related property.
		/// </value>
		public string IsEnabledByProperty { get; set; }

		/// <summary>
		/// Gets or sets the value that enables the property / cell.
		/// </summary>
		/// <remarks>This property is used if the <see cref="IsEnabledByProperty"/> property is set.</remarks>
		public object IsEnabledByValue { get; set; }

		/// <summary>
		/// Gets or sets the name of a property that is used to store just loaded image.
		/// </summary>
		/// <value>
		/// The name of the related property.
		/// </value>
		public string CachedImageProperty { get; set; }
	}
}