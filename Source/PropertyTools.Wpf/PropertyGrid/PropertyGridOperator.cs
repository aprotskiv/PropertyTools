// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PropertyGridOperator.cs" company="PropertyTools">
//   Copyright (c) 2014 PropertyTools contributors
// </copyright>
// <summary>
//   Cretes a model for the PropertyGrid control.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace PropertyTools.Wpf
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Globalization;
    using System.Linq;
    using System.Windows;
    using System.Windows.Data;

    using PropertyTools.DataAnnotations;
    using PropertyTools.Wpf.Common;
    using PropertyTools.Wpf.Extensions;
    using PropertyTools.Wpf.Operators;

    /// <summary>
    /// Creates a model for the <see cref="PropertyGrid" /> control.
    /// </summary>
    public class PropertyGridOperator : DefaultLocalizableOperator, IPropertyGridOperator
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyGridOperator" /> class.
        /// </summary>
        public PropertyGridOperator()
        {
            this.EnabledPattern = "Is{0}Enabled";
            this.VisiblePattern = "Is{0}Visible";
            this.OptionalPattern = "Use{0}";
            this.InheritCategories = true;

            customPropertyDescriptorOperator = new DefaultPropertyDescriptorOperator();
        }

        /// <summary>
        /// Gets or sets the default name of the category.
        /// </summary>
        /// <value>The default name of the category.</value>
        public string DefaultCategoryName { get; set; }

        /// <summary>
        /// Gets or sets the default name of the tab.
        /// </summary>
        /// <value>The default name of the tab.</value>
        public string DefaultTabName { get; set; }

        /// <summary>
        /// Gets or sets the enabled pattern.
        /// </summary>
        /// <value>The enabled pattern.</value>
        public string EnabledPattern { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether each property should inherit the category attribute from the property declared before.
        /// </summary>
        public bool InheritCategories { get; set; }

        /// <summary>
        /// Gets or sets the optional pattern.
        /// </summary>
        /// <value>The optional pattern.</value>
        public string OptionalPattern { get; set; }

        /// <summary>
        /// Gets or sets the visible pattern.
        /// </summary>
        /// <value>The visible pattern.</value>
        public string VisiblePattern { get; set; }

        /// <summary>
        /// Gets or sets the current category.
        /// </summary>
        /// <value>The current category.</value>
        protected string CurrentCategory { get; set; }

        /// <summary>
        /// Gets or sets the declaring type of the current category.
        /// </summary>
        /// <value>The type of the current category.</value>
        protected Type CurrentCategoryDeclaringType { get; set; }

        /// <summary>
        /// Gets or sets the type of the current component.
        /// </summary>
        /// <value>The type of the current component.</value>
        /// <remarks>This is used to avoid that Category attributes are inherited from superclass to subclass.</remarks>
        protected Type CurrentDeclaringType { get; set; }

        /// <summary>
        /// Creates the property model.
        /// </summary>
        /// <param name="instance">The instance.</param>
        /// <param name="isEnumerable">if set to <c>true</c> [is enumerable].</param>
        /// <param name="options">The options.</param>
        /// <returns>
        /// A sorted list of <see cref="Tab" /> .
        /// </returns>
        public virtual IEnumerable<Tab> CreateModel(object instance, bool isEnumerable, IPropertyGridOptions options)
        {
            if (instance == null)
            {
                return null;
            }

            this.Reset();

            var tabs = new Dictionary<string, Tab>();
            foreach (var pi in this.CreatePropertyItems(instance, options).OrderBy(t => t.SortIndex))
            {
                var tabHeader = pi.Tab ?? string.Empty;
                if (!tabs.ContainsKey(tabHeader))
                {
                    tabs.Add(tabHeader, new Tab { Header = pi.Tab });
                }

                var tab = tabs[tabHeader];
                var category = pi.Category;
                var group = tab.Groups.FirstOrDefault(g => g.Header == category);
                if (group == null)
                {
                    group = new Group { Header = pi.Category, Name = pi.CategoryIdentifier };
                    tab.Groups.Add(group);
                }

                if (tab.TabIndex == null)
                {
                    tab.TabIndex = pi.TabSortIndex;
                }
                else if (pi.TabSortIndex != null && pi.TabSortIndex != tab.TabIndex)
                {
                    throw new ApplicationException(
                        String.Format("Two or more different tab indecies ({0} and {1}) are set for same tab '{2}'.",
                            tab.TabIndex, pi.TabSortIndex, tabHeader
                    ));
                }

                if (group.GroupSortIndex == null)
                {
                    group.GroupSortIndex = pi.GroupSortIndex;
                }
                else if (pi.GroupSortIndex != null && pi.GroupSortIndex != group.GroupSortIndex)
                {
                    throw new ApplicationException(
                        String.Format("Two or more different group indecies ({0} and {1}) are set for same group '{2}'.",
                            group.GroupSortIndex, pi.GroupSortIndex, group.Name
                    ));
                }

                group.Properties.Add(pi);
            }

            return tabs.Values
                .OrderBy(t => t.TabIndex ?? 0) // sorting tabs
                .Select(t => t.SortGroups()) // sorting groups inside tab
                .ToList();
        }

        /// <summary>
        /// Creates a property item.
        /// </summary>
        /// <param name="pd">The property descriptor.</param>
        /// <param name="propertyDescriptors">The property descriptors.</param>
        /// <param name="instance">The instance.</param>
        /// <returns>
        /// A property item.
        /// </returns>
        public virtual PropertyItem CreatePropertyItem(PropertyDescriptor pd, PropertyDescriptorCollection propertyDescriptors, object instance)
        {
            var pi = this.CreateCore(pd, propertyDescriptors);
            this.SetProperties(pi, instance);
            return pi;
        }

        /// <summary>
        /// Resets this factory.
        /// </summary>
        public void Reset()
        {
            this.CurrentCategory = null;
            this.CurrentDeclaringType = null;
            this.CurrentCategoryDeclaringType = null;
        }

        /// <summary>
        /// Creates property items for all properties in the specified object.
        /// </summary>
        /// <param name="instance">The object instance.</param>
        /// <param name="options">The options.</param>
        /// <returns>
        /// Enumeration of PropertyItem.
        /// </returns>
        protected virtual IEnumerable<PropertyItem> CreatePropertyItems(object instance, IPropertyGridOptions options)
        {
            var properties = this.GetPropertyCollection(instance);
            foreach (var pd in this.GetVisibleProperties(properties, instance, options))
            {
                yield return this.CreatePropertyItem(pd, properties, instance);
            }
        }

        /// <summary>
        /// Gets the property descriptor collection for the specified object type.
        /// </summary>
        /// <param name="instanceType">The instance type.</param>
        /// <returns>The property collection</returns>
        protected virtual PropertyDescriptorCollection GetPropertyCollection(Type instanceType)
        {
            var properties = TypeDescriptor.GetProperties(instanceType);
            return properties;
        }

        /// <summary>
        /// Gets the property descriptor collection for the specified object.
        /// </summary>
        /// <param name="instance">The object instance.</param>
        /// <returns>The property collection</returns>
        protected virtual PropertyDescriptorCollection GetPropertyCollection(object instance)
        {
            var instanceType = instance.GetType();

            // check if the MetadataTypeAttribute is set
            var metadataTypeAttribute = instanceType.GetCustomAttributes(typeof(MetadataTypeAttribute), true)
                                     .OfType<MetadataTypeAttribute>().FirstOrDefault();
            PropertyDescriptorCollection properties;
            if (metadataTypeAttribute != null)
            {
                // use the metadata type for reflection
                instanceType = metadataTypeAttribute.MetadataClassType;
                properties = TypeDescriptor.GetProperties(instanceType);
            }
            else
            {
                properties = TypeDescriptor.GetProperties(instance);

                // When the instance implements ICustomTypeDescriptor (e.g. DbConnectionStringBuilder),
                // GetProperties() may return descriptors whose GetValue/SetValue read raw dictionary
                // entries rather than delegating to the typed CLR property accessors.  WPF binding also
                // routes through ICustomTypeDescriptor, so it receives null or a plain string instead of
                // the expected bool / enum / byte[] value.  Replacing each such descriptor with the
                // corresponding reflection-backed descriptor restores correct typed access (issue #288).
                if (instance is ICustomTypeDescriptor)
                {
                    properties = ReplaceWithReflectionDescriptors(properties, instanceType);
                }
            }

            return properties;
        }

        /// <summary>
        /// Replaces descriptors obtained from <see cref="ICustomTypeDescriptor" /> with the
        /// corresponding reflection-based descriptors from <paramref name="instanceType" />.
        /// Descriptors that have no matching CLR property (e.g. dynamic keys) are kept as-is.
        /// </summary>
        /// <param name="properties">The descriptor collection from ICustomTypeDescriptor.</param>
        /// <param name="instanceType">The concrete type of the source object.</param>
        /// <returns>A new collection where each descriptor uses CLR reflection for value access.</returns>
        private static PropertyDescriptorCollection ReplaceWithReflectionDescriptors(
            PropertyDescriptorCollection properties, Type instanceType)
        {
            var typeDescriptors = TypeDescriptor.GetProperties(instanceType);
            var result = new List<PropertyDescriptor>(properties.Count);

            foreach (PropertyDescriptor pd in properties)
            {
                // Prefer the reflection-backed descriptor so that GetValue/SetValue invoke the
                // actual CLR property getter/setter instead of the ICustomTypeDescriptor override.
                var reflectPd = typeDescriptors[pd.Name];
                result.Add(reflectPd ?? pd);
            }

            return new PropertyDescriptorCollection(result.ToArray());
        }

        /// <summary>
        /// Gets the visible properties from the specified property descriptor collection.
        /// </summary>
        /// <param name="properties">The property descriptor collection.</param>
        /// <param name="instance">The object instance.</param>
        /// <param name="options">The options.</param>
        /// <returns>A sequence of property descriptors.</returns>
        protected IEnumerable<PropertyDescriptor> GetVisibleProperties(PropertyDescriptorCollection properties, object instance, IPropertyGridOptions options)
        {
            var instanceType = instance.GetType();

            foreach (PropertyDescriptor pd in this.customPropertyDescriptorOperator.GetBrowsableProperties(properties, instance))
            {
                if (options.ShowDeclaredOnly && pd.ComponentType != instanceType)
                {
                    continue;
                }

                // Read-only properties
                if (!options.ShowReadOnlyProperties && pd.IsReadOnly(instanceType))
                {
                    continue;
                }

                // If RequiredAttribute is set, skip properties that don't have the given attribute
                if (options.RequiredAttribute != null && pd.GetFirstAttributeOrDefault(options.RequiredAttribute) == null)
                {
                    continue;
                }

                yield return pd;
            }
        }

        /// <summary>
        /// Creates the property item instance.
        /// </summary>
        /// <param name="pd">The property descriptor.</param>
        /// <param name="propertyDescriptors">The collection of property descriptors.</param>
        /// <returns>
        /// A property item.
        /// </returns>
        protected virtual PropertyItem CreateCore(PropertyDescriptor pd, PropertyDescriptorCollection propertyDescriptors)
        {
            return new PropertyItem(pd, propertyDescriptors);
        }

        /// <summary>
        /// Sets the properties.
        /// </summary>
        /// <param name="pi">The property item.</param>
        /// <param name="instance">The instance.</param>
        protected virtual void SetProperties(PropertyItem pi, object instance)
        {
            var instanceType = instance.GetType();
            var tabName = this.DefaultTabName ?? instanceType.Name;
            var categoryName = this.DefaultCategoryName;

            // find the declaring type
            var declaringType = pi.Descriptor.ComponentType;
            var propertyInfo = instance.GetType().GetProperty(pi.Descriptor.Name, pi.Descriptor.PropertyType); // original 'Descriptor.PropertyType'
            if (propertyInfo != null)
            {
                declaringType = propertyInfo.DeclaringType;
            }

            // override 'Descriptor.PropertyType' with runtime Type
            pi.DescriptorPropertyType = customPropertyDescriptorOperator.GetDescriptorPropertyType(pi.Descriptor, declaringType, instance);

            if (pi.PropertyType.IsEnumOrNullableEnum())
            {
                pi.EnumMetadata = new EnumPropertyMetadata();
            }

            if (declaringType != this.CurrentDeclaringType)
            {
                this.CurrentCategory = null;
            }

            this.CurrentDeclaringType = declaringType;

            if (!this.InheritCategories)
            {
                this.CurrentCategory = null;
            }

            var caCategory = customPropertyDescriptorOperator.GetCategory(pi.Descriptor, declaringType, instance);
            if (caCategory != null)
            {
                this.CurrentCategory = caCategory;
                this.CurrentCategoryDeclaringType = declaringType;
            }

            var category = this.CurrentCategory ?? this.DefaultCategoryName;
            if (category != null)
            {
                var items = category.Split('|');
                if (items.Length == 2)
                {
                    tabName = items[0];
                    categoryName = items[1];
                }

                if (items.Length == 1)
                {
                    categoryName = items[0];
                }
            }

            var displayName = customPropertyDescriptorOperator.GetDisplayName(pi.Descriptor, declaringType, instance,
                    hasLocalizableOperator: HasLocalizableOperator()
                );
            var description = customPropertyDescriptorOperator.GetDescription(pi.Descriptor, declaringType, instance);

            pi.CategoryIdentifier = categoryName;

            // set tab/group sort index
            pi.TabSortIndex = customPropertyDescriptorOperator.GetTabSortIndex(pi.Descriptor, declaringType, instance);
            pi.GroupSortIndex = customPropertyDescriptorOperator.GetGroupSortIndex(pi.Descriptor, declaringType, instance);

            // Localize the strings
            pi.DisplayName = this.GetLocalizedString(displayName, declaringType, instance.GetType(), LocalizableResourceKind.Name,
                customPropertyDescriptorOperator.GetDisplayName_ResourceClasses(pi.Descriptor, declaringType, instance)
            );

            if (customPropertyDescriptorOperator.IsDescriptionLocalizedAlready(pi.Descriptor, declaringType, instance))
			{
				pi.Description = description;
			}
			else
			{ 
				pi.Description = this.GetLocalizedDescription(description, declaringType, instance.GetType(),
                    customPropertyDescriptorOperator.GetDescription_ResourceClasses(pi.Descriptor, declaringType, instance)
				);
			}
            
            pi.Category = this.GetLocalizedString(categoryName, this.CurrentCategoryDeclaringType, instance.GetType(), LocalizableResourceKind.Category,
                customPropertyDescriptorOperator.GetCategory_ResourceClasses(pi.Descriptor, declaringType, instance)
            );
            
            pi.Tab = this.GetLocalizedString(tabName, this.CurrentCategoryDeclaringType, instance.GetType(), LocalizableResourceKind.Tab,
                customPropertyDescriptorOperator.GetCategory_ResourceClasses(pi.Descriptor, declaringType, instance)
            );

            pi.IsReadOnly = customPropertyDescriptorOperator.IsReadOnly(pi.Descriptor, declaringType, instance);

            // Find descriptors by convention
            pi.IsEnabledDescriptor = pi.GetDescriptor(string.Format(this.EnabledPattern, pi.PropertyName));
            var isVisibleDescriptor = pi.GetDescriptor(string.Format(this.VisiblePattern, pi.PropertyName));
            if (isVisibleDescriptor != null)
            {
                pi.IsVisibleDescriptor = isVisibleDescriptor;
                pi.IsVisibleValue = true;
            }

            pi.OptionalDescriptor = pi.GetDescriptor(string.Format(this.OptionalPattern, pi.PropertyName));

            SetDynamicProperties(pi, instance, declaringType);

            foreach (Attribute attribute in pi.Descriptor.Attributes)
            {
                this.SetAttribute(attribute, pi, instance);
            }

            pi.IsOptional = pi.IsOptional || pi.OptionalDescriptor != null;

            if (pi.PropertyType == typeof(TimeSpan) && pi.Converter == null)
            {
                pi.Converter = new TimeSpanToStringConverter();
                pi.ConverterParameter = pi.FormatString;
            }

            if (pi.PropertyType == typeof(TimeSpan) && pi.Converter == null)
            {
                pi.Converter = new TimeSpanToStringConverter();
                pi.ConverterParameter = pi.FormatString;
            }

            var underlyingType = Nullable.GetUnderlyingType(pi.PropertyType);
            if ((pi.PropertyType == typeof(DateTime) || underlyingType == typeof(DateTime))
                && pi.Converter == null
                && !string.IsNullOrWhiteSpace(pi.FormatString))
            {
                pi.Converter = new DateTimeToStringConverter();
                pi.ConverterParameter = pi.FormatString;
            }

            pi.TrySetEnumMetadata(this, customPropertyDescriptorOperator, instance);
        }
        
        private void SetDynamicProperties(PropertyItem pi, object instance, Type declaringType)
        {
            var (isOptonal, optionalPropertyName) = customPropertyDescriptorOperator.GetOptional(pi.Descriptor, declaringType, instance);
            if (isOptonal)
            {
                pi.IsOptional = true;

                if (optionalPropertyName != null)
                {
                    pi.OptionalDescriptor = pi.GetDescriptor(optionalPropertyName);
                }
            }

            var (selectorStyle, radioButtonsLimit) = customPropertyDescriptorOperator.GetSelectorStyle(pi.Descriptor, declaringType, instance);
            if (selectorStyle != null)
            {
                pi.SelectorStyle = selectorStyle.Value;
                pi.RadioButtonsLimit = radioButtonsLimit;
            }

            var selectorMode = customPropertyDescriptorOperator.GetSelectorMode(pi.Descriptor, declaringType, instance);
            if (selectorMode != null)
            {
                pi.SelectorMode = selectorMode.Value;
            }

            var svPath = customPropertyDescriptorOperator.GetSelectedValuePath(pi.Descriptor, declaringType, instance);
            if (svPath != null)
            {
                pi.SelectedValuePath = svPath;
            }

            var dmPath = customPropertyDescriptorOperator.GetDisplayMemberPath(pi.Descriptor, declaringType, instance);
            if (dmPath != null)
            {
                pi.DisplayMemberPath = dmPath;
            }

            var itemSourcePropertyName = customPropertyDescriptorOperator.GetItemsSourceProperty(pi.Descriptor, declaringType, instance);
            if (itemSourcePropertyName != null)
            {
                string itemsSourceDescriptor_PropertyNameOnly;

                var arrayIndex = itemSourcePropertyName.IndexOf('[');
                if (arrayIndex >= 0)
                {
                    itemsSourceDescriptor_PropertyNameOnly = itemSourcePropertyName.Substring(0, arrayIndex);
                    pi.ItemsSourceDescriptor_PropertyNameWithIndexer = itemSourcePropertyName;
                }
                else
                {
                    itemsSourceDescriptor_PropertyNameOnly = itemSourcePropertyName;
                }

                pi.ItemsSourceDescriptor = pi.GetDescriptor(itemsSourceDescriptor_PropertyNameOnly);
            }

            var converterType = customPropertyDescriptorOperator.GetConverterType(pi.Descriptor, declaringType, instance);
            if (converterType != null)
            {
                pi.Converter = Activator.CreateInstance(converterType) as IValueConverter;
            }

            var isEditable = customPropertyDescriptorOperator.IsEditable(pi.Descriptor, declaringType, instance);
            if (isEditable != null)
            {
                pi.IsEditable = isEditable.Value;
            }

            var sortIndex = customPropertyDescriptorOperator.GetSortIndex(pi.Descriptor, declaringType, instance);
            if (sortIndex != null)
            {
                pi.SortIndex = sortIndex.Value;
            }

            var formatString = customPropertyDescriptorOperator.GetFormatString(pi.Descriptor, declaringType, instance);
            if (formatString != null)
            {
                pi.FormatString = formatString;
            }

            var (enableByPropertyName, enableByPropertyValue) =
               customPropertyDescriptorOperator.GetEnableByAttribute(pi.Descriptor, declaringType, instance);
            if (enableByPropertyName != null)
            {
                pi.IsEnabledDescriptor = pi.GetDescriptor(enableByPropertyName);
                pi.IsEnabledValue = enableByPropertyValue;
            }

            var dataType = customPropertyDescriptorOperator.GetDataType(pi.Descriptor, declaringType, instance);
            if (dataType != null)
            {
                pi.DataTypes.Add(dataType.Value);
                switch (dataType.Value)
                {
                    case DataType.MultilineText:
                        pi.AcceptsReturn = true;
                        break;
                    case DataType.Password:
                        pi.IsPassword = true;
                        break;
                }
            }

            ProgressAttribute? pa = customPropertyDescriptorOperator.GetEntire<ProgressAttribute>(pi.Descriptor, declaringType, instance);
            if (pa != null)
            {
                pi.IsProgress = true;
                pi.ProgressMinimum = pa.Minimum;
                pi.ProgressMaximum = pa.Maximum;
            }

            SlidableAttribute? sa = customPropertyDescriptorOperator.GetEntire<SlidableAttribute>(pi.Descriptor, declaringType, instance);
            if (sa != null)
            {
                pi.IsSlidable = true;
                pi.SliderMinimum = sa.Minimum;
                pi.SliderMaximum = sa.Maximum;
                pi.SliderSmallChange = sa.SmallChange;
                pi.SliderLargeChange = sa.LargeChange;
                pi.SliderSnapToTicks = sa.SnapToTicks;
                pi.SliderTickFrequency = sa.TickFrequency;
            }

            SpinnableAttribute? spa = customPropertyDescriptorOperator.GetEntire<SpinnableAttribute>(pi.Descriptor, declaringType, instance);
            if (spa != null)
            {
                pi.IsSpinnable = true;
                pi.SpinMinimum = spa.Minimum;
                pi.SpinMaximum = spa.Maximum;
                pi.SpinSmallChange = spa.SmallChange;
                pi.SpinLargeChange = spa.LargeChange;
            }
        }

        /// <summary>
        /// Sets the attribute.
        /// </summary>
        /// <param name="attribute">The attribute.</param>
        /// <param name="pi">The pi.</param>
        /// <param name="instance">The instance.</param>
        protected virtual void SetAttribute(Attribute attribute, PropertyItem pi, object instance)
        {
            var f = attribute as FontAttribute;
            if (f != null)
            {
                pi.FontSize = f.FontSize;
                pi.FontWeight = f.FontWeight;
                pi.FontFamily = f.FontFamily;
            }

            var fp = attribute as FontPreviewAttribute;
            if (fp != null)
            {
                pi.PreviewFonts = true;
                pi.FontSize = fp.Size;
                pi.FontWeight = fp.Weight;
                pi.FontFamilyPropertyDescriptor = pi.GetDescriptor(fp.FontFamilyPropertyName);
            }

            if (attribute is FontFamilySelectorAttribute)
            {
                pi.IsFontFamilySelector = true;
            }

            var ifpa = attribute as InputFilePathAttribute;
            if (ifpa != null)
            {
                pi.IsFilePath = true;
                pi.IsFileOpenDialog = true;
                pi.FilePathFilter = ifpa.Filter;
                pi.FilePathDefaultExtension = ifpa.DefaultExtension;
            }

            var ofpa = attribute as OutputFilePathAttribute;
            if (ofpa != null)
            {
                pi.IsFilePath = true;
                pi.IsFileOpenDialog = false;
                pi.FilePathFilter = ofpa.Filter;
                pi.FilePathDefaultExtension = ofpa.DefaultExtension;
            }

			if (attribute is CopyToClipboardTextAttribute)
			{
				pi.IsCopyToClipboardText = true;
			}

			if (attribute is DirectoryPathAttribute)
            {
                pi.IsDirectoryPath = true;
            }

            var cpa = attribute as ColumnsPropertyAttribute;
            if (cpa != null)
            {
                // allow static and non-static properties
                var instanceType = instance?.GetType();
                var columns = instanceType?.GetProperty(cpa.PropertyName)?.GetValue(instance) as IEnumerable<Column>;
                if (columns != null)
                {
                    var glc = new GridLengthConverter();
                    foreach (Column column in columns)
                    {
                        IValueConverter converter = null;
                        Type elementType = null;
                        object toolTip = null;
                        if (pi.ActualPropertyType.HasElementType)
                            elementType = pi.ActualPropertyType.GetElementType();
                        else if (typeof(ICollection).IsAssignableFrom(pi.ActualPropertyType))
                        {
                            try
                            {
                                Type[] genericArguments = pi.ActualPropertyType.GetGenericArguments();
                                if (genericArguments.Length > 0)
                                    elementType = genericArguments[0];
                            }
                            catch
                            {
                            }
                        }

                        if (elementType != null)
                        {
                            var elementProperty = GetPropertyCollection(elementType).Cast<PropertyDescriptor>()
                                .FirstOrDefault(x => x.Name == column.PropertyName);

                            var converterType = customPropertyDescriptorOperator.GetConverterType(elementProperty, elementType, instance: instance);
                            if (converterType != null)
                            {
                                converter = Activator.CreateInstance(converterType) as IValueConverter;
                            }

                            string description = customPropertyDescriptorOperator.GetDescription(elementProperty, elementType, instance: instance);

                            if (!string.IsNullOrWhiteSpace(description))
                            {
                                toolTip = this.GetLocalizedString(description, declaringType: column.GetType(), instanceType: instanceType, LocalizableResourceKind.Description);
                            }
                        }

                        var cd = new ColumnDefinition
                        {
                            PropertyName = column.PropertyName,
                            Header = this.GetLocalizedString(column.Header, declaringType: elementType, instance.GetType(), LocalizableResourceKind.Name),
                            FormatString = column.FormatString,
                            Width = (GridLength)(glc.ConvertFromInvariantString(column.Width) ?? GridLength.Auto),
                            IsReadOnly = column.IsReadOnly,
							IsEnabledByProperty = column.IsEnabledByProperty,
							IsEnabledByValue = column.IsEnabledByValue,
							CachedImageProperty = column.CachedImageProperty,
							HorizontalAlignment = StringUtilities.ToHorizontalAlignment(column.Alignment.ToString(CultureInfo.InvariantCulture)),
                            Converter = converter,
                            Tooltip = toolTip,
                            CanSort = column.IsSortable,
                            SelectorStyle = column.SelectorStyle,
                            SelectorMode = column.SelectorMode,
                            AutoUpdateText = column.AutoUpdateText,
							DataTypes = column.DataTypes,
						}.ConfigureSelectorDefinition(column);

                        if (column.ItemsSourcePropertyName != null)
                        {
                            // use instance.GetType to be able to fetch static properties also
                            var p = instance.GetType().GetProperties().FirstOrDefault(x => x.Name == column.ItemsSourcePropertyName);
                            cd.ItemsSource = p?.GetValue(instance) as IEnumerable;
                        }

                        pi.Columns.Add(cd);
                    }
                }
            }

            var la = attribute as ListAttribute;
            if (la != null)
            {
                pi.ListCanAdd = la.CanAdd;
                pi.ListCanRemove = la.CanRemove;
                pi.ListMaximumNumberOfItems = la.MaximumNumberOfItems;
            }

            var ida = attribute as InputDirectionAttribute;
            if (ida != null)
            {
                pi.InputDirection = ida.InputDirection;
            }

            var eia = attribute as EasyInsertAttribute;
            if (eia != null)
            {
                pi.IsEasyInsertByKeyboardEnabled = eia.EasyInsertByKeyboard;
                pi.IsEasyInsertByMouseEnabled = eia.EasyInsertByMouse;
            }


            var vba = attribute as VisibleByAttribute;
            if (vba != null)
            {
                pi.IsVisibleDescriptor = pi.GetDescriptor(vba.PropertyName);
                pi.IsVisibleValue = vba.PropertyValue;
            }

            var ila = attribute as IndentationLevelAttribute;
            if (ila != null)
            {
                pi.IndentationLevel = ila.IndentationLevel;
            }

            var ra = attribute as EnableByRadioButtonAttribute;
            if (ra != null)
            {
                pi.RadioDescriptor = pi.GetDescriptor(ra.PropertyName);
                pi.RadioDescriptorPropertyType = customPropertyDescriptorOperator.GetDescriptorPropertyType(pi.RadioDescriptor, null, instance);
                pi.RadioValue = ra.Value;
            }

            if (attribute is CommentAttribute)
            {
                pi.IsComment = true;
            }

            if (attribute is ContentAttribute)
            {
                pi.IsContent = true;
            }

			var isAutoUpdateText = customPropertyDescriptorOperator.GetAutoUpdateText(pi.Descriptor, pi.Descriptor.ComponentType, instance);
			if (isAutoUpdateText == true)
            {
                pi.AutoUpdateText = true;
            }

			if (attribute is TextWrappingAttribute twa 
				&& Enum.TryParse<System.Windows.TextWrapping>(twa.TextWrapping.ToString(), out var textWrapping))
			{
				pi.TextWrapping = textWrapping;
			}

            var liispa = attribute as ListItemItemsSourcePropertyAttribute;
            if (liispa != null)
            {
                var p = TypeDescriptor.GetProperties(instance)[liispa.PropertyName];
                var listItemItemsSource = p != null ? p.GetValue(instance) as IEnumerable : null;
                pi.ListItemItemsSource = listItemItemsSource;
            }

            var clpa = attribute as CheckableItemsAttribute;
            if (clpa != null)
            {
                pi.CheckableItemsIsCheckedPropertyName = clpa.IsCheckedPropertyName;
                pi.CheckableItemsContentPropertyName = clpa.ContentPropertyName;
            }

            var rpa = attribute as BasePathPropertyAttribute;
            if (rpa != null)
            {
                pi.RelativePathDescriptor = pi.GetDescriptor(rpa.BasePathPropertyName);
            }

            var fa = attribute as FilterPropertyAttribute;
            if (fa != null)
            {
                pi.FilterDescriptor = pi.GetDescriptor(fa.PropertyName);
            }

            var dea = attribute as DefaultExtensionPropertyAttribute;
            if (dea != null)
            {
                pi.DefaultExtensionDescriptor = pi.GetDescriptor(dea.PropertyName);
            }



            var wpa = attribute as WidePropertyAttribute;
            if (wpa != null)
            {
                pi.HeaderPlacement = wpa.ShowHeader ? HeaderPlacement.Above : HeaderPlacement.Hidden;
            }

            var wia = attribute as WidthAttribute;
            if (wia != null)
            {
                pi.Width = wia.Width;
            }

            var hpa = attribute as HeaderPlacementAttribute;
            if (hpa != null)
            {
                pi.HeaderPlacement = hpa.HeaderPlacement;
            }

            var ha = attribute as HorizontalAlignmentAttribute;
            if (ha != null)
            {
                pi.HorizontalAlignment = ha.HorizontalAlignment;
            }

            var hea = attribute as HeightAttribute;
            if (hea != null)
            {
                pi.Height = hea.Height;
                pi.MinimumHeight = hea.MinimumHeight;
                pi.MaximumHeight = hea.MaximumHeight;
                pi.AcceptsReturn = true;
            }

            var dgdrha = attribute as DataGridDefaultRowHeightAttribute;
            if (dgdrha != null)
            {
                pi.DataGridDefaultRowHeightInPixels = dgdrha.Pixels;
                pi.DataGridDefaultRowHeightAuto = dgdrha.IsAuto();
            }

            var fta = attribute as FillTabAttribute;
            if (fta != null)
            {
                pi.FillTab = true;
                pi.AcceptsReturn = true;
            }
        }

        /// <summary>
        /// Gets or set propertyDescriptor operator.
        /// </summary>
        /// <remarks>
        /// Call <see cref="UsePropertyDescriptorOperator(IPropertyDescriptorOperator)"/> to assign new <see cref="IPropertyDescriptorOperator"/>.
        /// </remarks>
        protected IPropertyDescriptorOperator customPropertyDescriptorOperator { get; private set; }

        /// <inheritdoc/>
        public void UsePropertyDescriptorOperator(IPropertyDescriptorOperator propertyDescriptorOperator)
        {
            ArgumentNullException.ThrowIfNull(propertyDescriptorOperator);

            customPropertyDescriptorOperator = propertyDescriptorOperator;
        }

        public IPropertyDescriptorOperator GetPropertyDescriptorOperator() => customPropertyDescriptorOperator;        
    }
}