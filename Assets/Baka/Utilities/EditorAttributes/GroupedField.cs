using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Baka.Utilities
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class GroupedField : Attribute
    {
        public string GroupName = "Misc";

        public GroupedField()
        {
        }
    }

    public class GroupedFieldSlider : GroupedField
    {
        public float MinValue;
        public float MaxValue;
    }

// Create a few Extensions for easy management. These fetches Fields and Properties with the Grouped Attribute
    public static class MyExtensions
    {
        static BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public | BindingFlags.SetProperty;

        public static List<PropertyInfo> GetPropertiesByGroup(this object obj, string groupName)
        {
            return GetGroupProperties(obj).Where(prop => ((GroupedField[])prop.GetCustomAttributes(typeof(GroupedField), false))[0].GroupName == groupName).ToList();
        }

        public static List<FieldInfo> GetFieldsByGroup(this object obj, string groupName)
        {
            return GetGroupFields(obj).Where(field => ((GroupedField[])field.GetCustomAttributes(typeof(GroupedField), false))[0].GroupName == groupName).ToList();
        }

        public static List<string> AllGroups(this object obj)
        {
            var list = obj.GetGroupFields().Select(field => ((GroupedField[])field.GetCustomAttributes(typeof(GroupedField), false))[0].GroupName);
            return list.Union(obj.GetGroupProperties().Select(prop => ((GroupedField[])prop.GetCustomAttributes(typeof(GroupedField), false))[0].GroupName)).ToList();
        }

        public static List<PropertyInfo> GetGroupProperties(this object obj)
        {
            List<PropertyInfo> infos = new List<PropertyInfo>();
            Type t = obj.GetType();
            infos.AddRange(t.GetProperties(flags).Where(prop => Attribute.IsDefined(prop, typeof(GroupedField))));

            //Loop through potential child classes
            while (t.BaseType != t && t.BaseType != null)
            {
                t = t.BaseType;
                if (t == typeof(object))
                    break;

                var newlist = t.GetProperties(flags).Where(prop => Attribute.IsDefined(prop, typeof(GroupedField)));
                infos.AddRange(newlist);
            }

            //Return Properties
            return infos;
        }

        public static List<FieldInfo> GetGroupFields(this object obj)
        {
            List<FieldInfo> infos = new List<FieldInfo>();
            Type t = obj.GetType();
            infos.AddRange(t.GetFields(flags).Where(field => Attribute.IsDefined(field, typeof(GroupedField))));

            while (t.BaseType != t && t.BaseType != null)
            {
                t = t.BaseType;
                if (t == typeof(object))
                    break;

                var newList = t.GetFields(flags).Where(field => Attribute.IsDefined(field, typeof(GroupedField)));
                infos.AddRange(newList);
            }

            return infos;
        }

        public static bool IsAttribute(this FieldInfo info, Type type)
        {
            return info.CustomAttributes.Count(t => type.IsAssignableFrom(t.AttributeType)) > 0;
        }

        public static GroupedField GetGroupedAttribute(this FieldInfo info)
        {
            if (IsAttribute(info, typeof(GroupedField)))
                return ((GroupedField[])info.GetCustomAttributes(typeof(GroupedField), false))[0];
            else return null;
        }
    }
}