// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ReflectionExtensions.cs" company="PropertyTools">
//   Copyright (c) 2014 PropertyTools contributors
// </copyright>
// <summary>
//   Provides reflection extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace PropertyTools.Wpf
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Linq;
    using System.Reflection;

    /// <summary>
    /// Provides reflection extensions.
    /// </summary>
    public static class ReflectionExtensions
    {
        /// <summary>
        /// Filters enum values based on the <see cref="DataAnnotations.EnumFilterAttribute" />.
        /// </summary>
        /// <param name="values">The enum values to filter.</param>
        /// <param name="filter">The filter attribute, or <c>null</c> to return all values unchanged.</param>
        /// <returns>The filtered values.</returns>
        public static List<object> FilterOnEnumFilterAttribute(this IEnumerable values, DataAnnotations.EnumFilterAttribute filter)
        {
            if (filter == null)
            {
                var result = new List<object>();
                foreach (var v in values)
                {
                    result.Add(v);
                }

                return result;
            }

            var items = filter.Items ?? new Enum[0];
            var res = new List<object>();

            foreach (var o in values)
            {
                var isListed = Array.Exists(items, item => item.Equals(o));
                if (filter.Mode == DataAnnotations.EnumFilterAttribute.FilteringMode.Include)
                {
                    if (isListed)
                    {
                        res.Add(o);
                    }
                }
                else
                {
                    if (!isListed)
                    {
                        res.Add(o);
                    }
                }
            }

            return res;
		}

		/// <summary>
		/// Filters on the <see cref="System.ComponentModel.BrowsableAttribute" /> and <see cref="PropertyTools.DataAnnotations.BrowsableAttribute" />.
		/// </summary>
		/// <typeparam name="T">The IEnumerable.</typeparam>
		/// <param name="arr">The IEnumerable.</param>
		/// <returns>
		/// The filtered values.
		/// </returns>
		public static List<object> EnumFilterOnBrowsableAttribute<T>(this T arr) where T : IEnumerable
		{
			return FilterOnBrowsableAttribute(arr.Cast<Enum>()).Cast<object>().ToList();
		}
			

        /// <summary>
        /// Filters on the <see cref="System.ComponentModel.BrowsableAttribute" /> and <see cref="PropertyTools.DataAnnotations.BrowsableAttribute" />.
        /// </summary>
        /// <typeparam name="T">The enumeration type.</typeparam>
        /// <param name="arr">The array.</param>
        /// <returns>
        /// The filtered values.
        /// </returns>
        public static List<T> FilterOnBrowsableAttribute<T>(this IEnumerable<T> arr) where T : Enum
        {
            // Default empty list
            var res = new List<T>();

            // Loop each item in the enumerable
            foreach (var o in arr)
            {
                // Get the field information for the current field
                var field = o.GetType().GetField(
                    o.ToString(), BindingFlags.Static | BindingFlags.GetField | BindingFlags.Public);
                if (field != null)
                {
                    // Get the Browsable attribute, if it is declared for this field
                    var browsable = field.GetCustomAttributes<System.ComponentModel.BrowsableAttribute>(true).FirstOrDefault();
                    if (browsable != null)
                    {
                        // It is declared, is it true or false?
                        if (browsable.Browsable)
                        {
                            // Is true - field is not hidden so add it to the result.
                            res.Add(o);
                        }

                        continue;
                    }

                    var browsable2 = field.GetCustomAttributes<DataAnnotations.BrowsableAttribute>(true).FirstOrDefault();
                    if (browsable2 != null)
                    {
                        // It is declared, is it true or false?
                        if (browsable2.Browsable)
                        {
                            // Is true - field is not hidden so add it to the result.
                            res.Add(o);
                        }

                        continue;
                    }

                    // Not declared so add it to the result
                    res.Add(o);
                }
                else
                {
                    // Can't evaluate, include it.
                    res.Add(o);
                }
            }

            return res;
        }

        /// <summary>
        /// Gets the attributes of the specified type.
        /// </summary>
        /// <typeparam name="T">The type of attribute to get.</typeparam>
        /// <param name="fieldInfo">The field info.</param>
        /// <param name="inherit">The inherit flag.</param>
        /// <returns>
        /// The attributes enumeration.
        /// </returns>
        public static IEnumerable<T> GetCustomAttributes<T>(this FieldInfo fieldInfo, bool inherit)
        {
            return fieldInfo.GetCustomAttributes(typeof(T), inherit).Cast<T>();
        }

        /// <summary>
        /// Return the first attribute of a given type for the specified property descriptor.
        /// </summary>
        /// <typeparam name="T">An attribute type.</typeparam>
        /// <param name="descriptor">The property descriptor.</param>
        /// <returns>The first attribute of the specified type.</returns>
        public static T GetFirstAttributeOrDefault<T>(this System.ComponentModel.PropertyDescriptor descriptor) where T : Attribute
        {
            return descriptor.Attributes.OfType<T>().FirstOrDefault();
        }

        /// <summary>
        /// Gets the value of the first attribute of the specified type.
        /// </summary>
        /// <typeparam name="T">The type of the attribute.</typeparam>
        /// <typeparam name="TResult">The type of the result.</typeparam>
        /// <param name="descriptor">The descriptor.</param>
        /// <param name="func">The mapping function.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <returns>The value returned from the mapping function, or the default value if the attribute was not found.</returns>
        public static TResult GetAttributeValue<T, TResult>(this System.ComponentModel.PropertyDescriptor descriptor, Func<T, TResult> func, TResult defaultValue = default(TResult)) where T : Attribute
        {
            var a = descriptor.Attributes.OfType<T>().FirstOrDefault();
            return a != null ? func(a) : defaultValue;
        }

        /// <summary>
        /// Gets the first attribute of the specified type.
        /// </summary>
        /// <param name="descriptor">The descriptor.</param>
        /// <param name="attributeType">Type of the attribute.</param>
        /// <returns>The first attribute of the specified type.</returns>
        public static Attribute GetFirstAttributeOrDefault(this System.ComponentModel.PropertyDescriptor descriptor, Type attributeType)
        {
            return descriptor.Attributes.Cast<Attribute>().FirstOrDefault(attributeType.IsInstanceOfType);
        }

        /// <summary>
        /// Determines whether the property is read-only.
        /// </summary>
        /// <param name="pd">The property descriptor.</param>
        /// <param name="instanceType">The instance type.</param>
        /// <returns><c>true</c> if the property is read-only; otherwise, <c>false</c>.</returns>
        public static bool IsReadOnly(this System.ComponentModel.PropertyDescriptor pd, Type instanceType)
        {
			if (pd.IsReadOnly)
			{
				return true;
			}

            var typeReadOnly1 = (instanceType ?? pd.ComponentType).GetCustomAttributes<ReadOnlyAttribute>(inherit: false).FirstOrDefault()?.IsReadOnly;
            var typeReadOnly2 = (instanceType ?? pd.ComponentType).GetCustomAttributes<PropertyTools.DataAnnotations.ReadOnlyAttribute>(inherit: false).FirstOrDefault()?.IsReadOnly;
			var propertyReadOnly1 = pd.GetAttributeValue<ReadOnlyAttribute, bool?>(a => a.IsReadOnly);
			var propertyReadOnly2 = pd.GetAttributeValue<PropertyTools.DataAnnotations.ReadOnlyAttribute, bool?>(a => a.IsReadOnly);

			return propertyReadOnly1 == true
				|| propertyReadOnly2 == true
				// ReadOnly attribute may be defined on class level
				|| ((typeReadOnly1 == true || typeReadOnly2 == true) && (propertyReadOnly1 != false) && (propertyReadOnly2 != false));
		}

        /// <summary>
        /// Gets the category for the specified property.
        /// </summary>
        /// <param name="pd">The property descriptor.</param>
        /// <returns>The category.</returns>
        public static string GetCategory(this System.ComponentModel.PropertyDescriptor pd)
        {
            var a = pd.GetFirstAttributeOrDefault<DataAnnotations.CategoryAttribute>();
            if (a != null)
            {
                return a.Category;
            }

            return pd.Category;
        }

        /// <summary>
        /// Gets the description for the specified property.
        /// </summary>
        /// <param name="pd">The property descriptor.</param>
        /// <returns>The description.</returns>
        public static string GetDescription(this System.ComponentModel.PropertyDescriptor pd)
        {
            var a = pd.GetFirstAttributeOrDefault<DataAnnotations.DescriptionAttribute>();
            if (a != null)
            {
                return a.Description;
            }

            return pd.Description;
        }

		/// <summary>
		/// Determines whether the description property already contains localized string or not.
		/// </summary>
		public static bool IsDescriptionLocalizedAlready(this System.ComponentModel.PropertyDescriptor pd)
		{
			var a = pd.GetFirstAttributeOrDefault<DataAnnotations.DescriptionAttribute>();
			if (a != null)
			{
				return a.IsLocalizedAlready == true;
			}

			return false;
		}

		/// <summary>
		/// Gets the display name for the specified property.
		/// </summary>
		/// <param name="pd">The property descriptor.</param>
		/// <returns>The display name.</returns>
		public static string GetDisplayName(this System.ComponentModel.PropertyDescriptor pd)
        {
            var a = pd.GetFirstAttributeOrDefault<DataAnnotations.DisplayNameAttribute>();
            if (a != null)
            {
                return a.DisplayName;
            }

            return pd.DisplayName;
        }

        /// <summary>
        /// Tries to get value matching field or property for target object.
        /// </summary>
        /// <param name="target">The target object</param>
        /// <param name="memberName">Field or property name</param>
        /// <param name="value">The output value of matching field or property</param>
        /// <returns>TRUE if matching field or property has been found. Otherwise returns FALSE</returns>
        public static bool TryGetFieldOrPropertyValue(object target, string memberName, out object value)
        {
            value = null;

            if (target != null && !string.IsNullOrEmpty(memberName))
            {
                var targetType = target.GetType();

                var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

                var propertyInfo = targetType.GetProperty(memberName, flags);
                if (propertyInfo != null)
                {
                    value = propertyInfo.GetValue(target, null);
                    return true;
                }
                else
                {
                    var fieldInfo = targetType.GetField(memberName, flags);
                    if (fieldInfo != null)
                    {
                        value = fieldInfo.GetValue(target);
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Tries to get value matching static field or property for target type.
        /// </summary>
        /// <param name="target">The target type</param>
        /// <param name="memberName">Static field or property name</param>
        /// <param name="value">The output value of matching static field or property</param>
        /// <returns>TRUE if matching static field or property has been found. Otherwise returns FALSE</returns>
        public static bool TryGetStaticFieldOrPropertyValue<T>(Type targetType, string memberName, out T value)
            where T: class
        {
            value = null;

            if (targetType != null && !string.IsNullOrEmpty(memberName))
            {
                var flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

                if (targetType.GetProperty(memberName, flags) is PropertyInfo propertyInfo)
                {
                    value = (T)propertyInfo.GetValue(null, null);
                    return true;
                }
                else if (targetType.GetField(memberName, flags) is FieldInfo fieldInfo)
                {
                    value = (T)fieldInfo.GetValue(null);
                    return true;
                }
                else if (targetType.GetMethod(memberName, flags) is MethodInfo methodInfo 
                    && methodInfo.ReturnType == typeof(T)) 
                {
                    // property was obfuscated as method
                    value = (T)methodInfo.Invoke(null, null);
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Gets the default enum value.
        /// </summary>
        /// <remarks>
        /// Enum value is resolved in following order:<para/>
        /// 1) enum member that corresponds to the <see cref="DefaultValueAttribute.Value"/> <para/>
        /// 2) enum member that has explicitly assigned the 0 value <para/>
        /// 3) first enum member
        /// </remarks>
        /// <typeparam name="T">defined enum type or 'Sytem.Enum' type</typeparam>
        /// <returns>The default enum value</returns>
        public static T GetEnumDefaultValue<T>()
            where T : struct, Enum
        {
            return (T)GetEnumDefaultValue(typeof(T));
        }

        /// <summary>
        /// Gets the default enum value.
        /// </summary>
        /// <remarks>
        /// Enum value is resolved in following order:<para/>
        /// 1) enum member that corresponds to the <see cref="DefaultValueAttribute.Value"/> <para/>
        /// 2) enum member that has explicitly assigned the 0 value <para/>
        /// 3) first enum member
        /// </remarks>
        /// <param name="enumType">The enum type</param>
        /// <returns>The default enum value</returns>
        /// <exception cref="ArgumentException">When <paramref name="enumType"/> is not an enum type</exception>
        public static Enum GetEnumDefaultValue(this Type enumType)
        {
            if (!enumType.IsEnum)
                throw new ArgumentException($"'{enumType.FullName}' must be an enum type", paramName: nameof(enumType));

            var attribute = enumType.GetCustomAttribute<DefaultValueAttribute>(inherit: false);
            if (attribute != null)
                return (Enum)Enum.ToObject(enumType, attribute.Value);

            var innerType = enumType.GetEnumUnderlyingType();
            var zero = Activator.CreateInstance(innerType);
            if (enumType.IsEnumDefined(zero))
                return (Enum)Enum.ToObject(enumType, zero);

            var values = enumType.GetEnumValues();
            return (Enum)values.GetValue(0);
        }

        /// <summary>
        /// Gets 0 number for enum type.
        /// </summary>
        /// <remarks>
        /// The enum type may not have enum member with explicitly assigned the 0 value.
        /// </remarks>
        /// <param name="enumType">The enum type</param>
        /// <returns> 0 number. The type may be one of integer types (<seealso cref="System.Int32"/>/<seealso cref="System.Int64"/>/<seealso cref="System.UInt64"/>)</returns>
        /// <exception cref="ArgumentException"></exception>
        public static object GetEnumZeroNumber(this Type enumType)
        {
            if (!enumType.IsEnum)
                throw new ArgumentException($"'{enumType.FullName}' must be an enum type", paramName: nameof(enumType));

            var innerType = enumType.GetEnumUnderlyingType();
            var zero = Activator.CreateInstance(innerType);
            return zero;
        }

        /// <summary>
        /// Checks if enum member has explicitly assigned the 0 value.
        /// </summary>
        /// <typeparam name="T">defined enum type or 'Sytem.Enum' type</typeparam>
        public static bool IsZeroFlag<T>(this T flag)
             where T : Enum
        {
            var enumType = flag.GetType();

            // 'long' can hold all possible values, except those which 'ulong' can hold.
            if (Enum.GetUnderlyingType(enumType) == typeof(ulong))
            {
                return System.Convert.ToUInt64(flag) == 0UL;
            }
            else
            {
                return System.Convert.ToInt64(flag) == 0L;
            }   
        }
        
        /// <summary>
        /// Sets flag in enum value
        /// </summary>
        /// <typeparam name="T">defined enum type or 'Sytem.Enum' type</typeparam>
        /// <param name="value">the enum value to be changed</param>
        /// <param name="flag">the flag to be set</param>        
        public static void SetFlag<T>(ref T value, T flag) 
            where T : Enum 
        {
            var enumType = value.GetType();

            // 'long' can hold all possible values, except those which 'ulong' can hold.
            if (Enum.GetUnderlyingType(enumType) == typeof(ulong))
            {
                ulong numericValue = Convert.ToUInt64(value);
                numericValue |= Convert.ToUInt64(flag);
                value = (T)Enum.ToObject(enumType, numericValue);
            }
            else
            {
                long numericValue = Convert.ToInt64(value);
                numericValue |= Convert.ToInt64(flag);
                value = (T)Enum.ToObject(enumType, numericValue);
            }
        }
        
        public static void CopyProperties(object src, object target)
        {
            var t = src.GetType();

            foreach (var pi in
                t.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).Where(
                    pi => pi.CanWrite && pi.GetIndexParameters().Length == 0))
            {
                pi.SetValue(target, pi.GetValue(src, null), null);
            }
        }
    }
}