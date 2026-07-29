using DbcParserLib.Model;
using DbcParserLib.Observers;
using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DbcParserLib.Parsers
{
    internal class PropertiesRelationDefinitionLineParser : ILineParser
    {
        private const string RelationTypeGroup = "RelationType";
        private const string AttributeNameGroup = "AttributeName";
        private const string MinIntGroup = "MinInt";
        private const string MaxIntGroup = "MaxInt";
        private const string MinFloatGroup = "MinFloat";
        private const string MaxFloatGroup = "MaxFloat";
        private const string IsIntegerValueGroup = "IsIntegerValue";
        private const string IsFloatValueGroup = "IsFloatValue";
        private const string IsStringValueGroup = "IsStringValue";
        private const string IsEnumValueGroup = "IsEnumValue";
        private const string EnumValueGroup = "EnumValue";

        private const string PropertiesDefinitionRelationLineStarter = "BA_DEF_REL_";

        private readonly string m_propertyDefinitionRelationParsingRegex =
            $@"BA_DEF_REL_\s+" +
            $@"(?<{RelationTypeGroup}>BU_SG_REL_|BU_BO_REL_|BU_EV_REL_)\s+" +
            $@"""(?<{AttributeNameGroup}>[a-zA-Z_][\w\-]*)""\s+" +
            $@"(?:" +
                $@"(?:(?<" + IsIntegerValueGroup + @">INT|HEX)\s+" +
                $@"(?<" + MinIntGroup + @">-?[\d\+eE]+)\s+" +
                $@"(?<" + MaxIntGroup + @">-?[\d\+eE]+))" +
                "|" +
                $@"(?:(?<" + IsFloatValueGroup + @">FLOAT)\s+" +
                $@"(?<" + MinFloatGroup + @">[\d\+\-eE.]+)\s+" +
                $@"(?<" + MaxFloatGroup + @">[\d\+\-eE.]+))" +
                "|" +
                $@"(?<" + IsStringValueGroup + @">STRING)" +
                "|" +
                $@"(?:(?<" + IsEnumValueGroup + @">ENUM)\s+" +
                $@"(?<" + EnumValueGroup + @">(?:""[^""]*"",\s*)*(?:""[^""]*"")))" +
            @")\s*;";


        private readonly IParseFailureObserver m_observer;


        public PropertiesRelationDefinitionLineParser(IParseFailureObserver observer)
        {
            m_observer = observer;
        }


        public bool TryParse(string line, IDbcBuilder builder, INextLineProvider nextLineProvider)
        {
            var cleanLine = line.Trim();

            if (cleanLine.StartsWith(PropertiesDefinitionRelationLineStarter) == false)
                return false;


            var match = Regex.Match(
                cleanLine,
                m_propertyDefinitionRelationParsingRegex);


            if (match.Success == false)
            {
                m_observer.PropertyDefinitionSyntaxError();
                return true;
            }


            var relationType =
                ParseRelationType(
                    match.Groups[RelationTypeGroup].Value);


            var customProperty = new CustomPropertyDefinition(m_observer)
            {
                Name = match.Groups[AttributeNameGroup].Value
            };


            CustomPropertyDataType dataType = CustomPropertyDataType.Integer;


            if (match.Groups[IsIntegerValueGroup].Value.Equals("INT"))
            {
                if (double.TryParse(
                        match.Groups[MinIntGroup].Value,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out var minValue) == false ||
                    double.TryParse(
                        match.Groups[MaxIntGroup].Value,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out var maxValue) == false)
                {
                    m_observer.PropertyDefinitionSyntaxError();
                    return true;
                }


                customProperty.IntegerCustomProperty =
                    new NumericCustomPropertyDefinition<int>
                    {
                        Minimum = Convert.ToInt32(minValue),
                        Maximum = Convert.ToInt32(maxValue)
                    };
            }
            else if (match.Groups[IsIntegerValueGroup].Value.Equals("HEX"))
            {
                dataType = CustomPropertyDataType.Hex;

                customProperty.HexCustomProperty =
                    new NumericCustomPropertyDefinition<int>
                    {
                        Minimum = int.Parse(
                            match.Groups[MinIntGroup].Value,
                            CultureInfo.InvariantCulture),

                        Maximum = int.Parse(
                            match.Groups[MaxIntGroup].Value,
                            CultureInfo.InvariantCulture)
                    };
            }
            else if (match.Groups[IsFloatValueGroup].Success)
            {
                dataType = CustomPropertyDataType.Float;

                customProperty.FloatCustomProperty =
                    new NumericCustomPropertyDefinition<double>
                    {
                        Minimum = double.Parse(
                            match.Groups[MinFloatGroup].Value,
                            CultureInfo.InvariantCulture),

                        Maximum = double.Parse(
                            match.Groups[MaxFloatGroup].Value,
                            CultureInfo.InvariantCulture)
                    };
            }
            else if (match.Groups[IsStringValueGroup].Success)
            {
                dataType = CustomPropertyDataType.String;

                customProperty.StringCustomProperty =
                    new StringCustomPropertyDefinition();
            }
            else if (match.Groups[IsEnumValueGroup].Success)
            {
                dataType = CustomPropertyDataType.Enum;

                customProperty.EnumCustomProperty =
                    new EnumCustomPropertyDefinition
                    {
                        Values = match.Groups[EnumValueGroup]
                            .Value
                            .Replace(Helpers.DoubleQuotes, string.Empty)
                            .Split(',')
                    };
            }


            customProperty.DataType = dataType;


            builder.AddRelationCustomProperty(
                relationType,
                customProperty);


            return true;
        }


        private RelationObjectType ParseRelationType(string value)
        {
            switch (value)
            {
                case "BU_SG_REL_":
                    return RelationObjectType.NodeSignal;

                case "BU_BO_REL_":
                    return RelationObjectType.NodeMessage;

                case "BU_EV_REL_":
                    return RelationObjectType.NodeEnvironment;

                default:
                    throw new InvalidOperationException(
                        $"Unknown relation type {value}");
            }
        }
    }
}