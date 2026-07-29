using NUnit.Framework;
using DbcParserLib.Model;
using DbcParserLib.Observers;
using DbcParserLib.Parsers;
using Moq;
using System.Collections.Generic;
using System.IO;

namespace DbcParserLib.Tests
{
    public class PropertiesRelationDefinitionLineParserTests
    {
        private MockRepository m_repository;

        [SetUp]
        public void Setup()
        {
            m_repository = new MockRepository(MockBehavior.Strict);
        }

        [TearDown]
        public void Teardown()
        {
            m_repository.VerifyAll();
        }

        private static List<ILineParser> CreateParser()
        {
            var observer = new SilentFailureObserver();

            return new List<ILineParser>()
            {
                new PropertiesRelationDefinitionLineParser(observer)
            };
        }


        private static bool ParseLine(
            string line,
            List<ILineParser> lineParser,
            IDbcBuilder builder,
            INextLineProvider nextLineProvider)
        {
            foreach (var parser in lineParser)
            {
                if (parser.TryParse(line, builder, nextLineProvider))
                    return true;
            }

            return false;
        }


        [Test]
        public void IntRelationDefinitionCustomPropertyIsParsedTest()
        {
            var builderMock = m_repository.Create<IDbcBuilder>();
            var nextLineProviderMock = m_repository.Create<INextLineProvider>();

            builderMock
                .Setup(x => x.AddRelationCustomProperty(
                    It.IsAny<RelationObjectType>(),
                    It.IsAny<CustomPropertyDefinition>()))
                .Callback<RelationObjectType, CustomPropertyDefinition>((relationType, property) =>
                {
                    Assert.Multiple(() =>
                    {
                        Assert.That(relationType, Is.EqualTo(RelationObjectType.NodeSignal));
                        Assert.That(property.Name, Is.EqualTo("GenSigTimeoutTime"));
                        Assert.That(property.DataType, Is.EqualTo(CustomPropertyDataType.Integer));

                        Assert.That(property.IntegerCustomProperty.Minimum, Is.EqualTo(0));
                        Assert.That(property.IntegerCustomProperty.Maximum, Is.EqualTo(65535));
                    });
                });


            var parsers = CreateParser();


            Assert.That(
                ParseLine(
                    @"BA_DEF_REL_ BU_SG_REL_ ""GenSigTimeoutTime"" INT 0 65535;",
                    parsers,
                    builderMock.Object,
                    nextLineProviderMock.Object),
                Is.True);
        }


        [Test]
        public void HexRelationDefinitionCustomPropertyIsParsedTest()
        {
            var builderMock = m_repository.Create<IDbcBuilder>();
            var nextLineProviderMock = m_repository.Create<INextLineProvider>();

            builderMock
                .Setup(x => x.AddRelationCustomProperty(
                    It.IsAny<RelationObjectType>(),
                    It.IsAny<CustomPropertyDefinition>()))
                .Callback<RelationObjectType, CustomPropertyDefinition>((relationType, property) =>
                {
                    Assert.Multiple(() =>
                    {
                        Assert.That(relationType, Is.EqualTo(RelationObjectType.NodeMessage));
                        Assert.That(property.Name, Is.EqualTo("TestHex"));
                        Assert.That(property.DataType, Is.EqualTo(CustomPropertyDataType.Hex));

                        Assert.That(property.HexCustomProperty.Minimum, Is.EqualTo(0));
                        Assert.That(property.HexCustomProperty.Maximum, Is.EqualTo(4095));
                    });
                });


            var parsers = CreateParser();


            Assert.That(
                ParseLine(
                    @"BA_DEF_REL_ BU_BO_REL_ ""TestHex"" HEX 0 4095;",
                    parsers,
                    builderMock.Object,
                    nextLineProviderMock.Object),
                Is.True);
        }


        [Test]
        public void FloatRelationDefinitionCustomPropertyIsParsedTest()
        {
            var builderMock = m_repository.Create<IDbcBuilder>();
            var nextLineProviderMock = m_repository.Create<INextLineProvider>();

            builderMock
                .Setup(x => x.AddRelationCustomProperty(
                    It.IsAny<RelationObjectType>(),
                    It.IsAny<CustomPropertyDefinition>()))
                .Callback<RelationObjectType, CustomPropertyDefinition>((relationType, property) =>
                {
                    Assert.Multiple(() =>
                    {
                        Assert.That(relationType, Is.EqualTo(RelationObjectType.NodeEnvironment));
                        Assert.That(property.Name, Is.EqualTo("FloatRelation"));
                        Assert.That(property.DataType, Is.EqualTo(CustomPropertyDataType.Float));

                        Assert.That(property.FloatCustomProperty.Minimum, Is.EqualTo(0));
                        Assert.That(property.FloatCustomProperty.Maximum, Is.EqualTo(10.5));
                    });
                });


            var parsers = CreateParser();


            Assert.That(
                ParseLine(
                    @"BA_DEF_REL_ BU_EV_REL_ ""FloatRelation"" FLOAT 0 10.5;",
                    parsers,
                    builderMock.Object,
                    nextLineProviderMock.Object),
                Is.True);
        }


        [Test]
        public void StringRelationDefinitionCustomPropertyIsParsedTest()
        {
            var builderMock = m_repository.Create<IDbcBuilder>();
            var nextLineProviderMock = m_repository.Create<INextLineProvider>();

            builderMock
                .Setup(x => x.AddRelationCustomProperty(
                    It.IsAny<RelationObjectType>(),
                    It.IsAny<CustomPropertyDefinition>()))
                .Callback<RelationObjectType, CustomPropertyDefinition>((relationType, property) =>
                {
                    Assert.Multiple(() =>
                    {
                        Assert.That(relationType, Is.EqualTo(RelationObjectType.NodeSignal));
                        Assert.That(property.Name, Is.EqualTo("RelationString"));
                        Assert.That(property.DataType, Is.EqualTo(CustomPropertyDataType.String));
                    });
                });


            var parsers = CreateParser();


            Assert.That(
                ParseLine(
                    @"BA_DEF_REL_ BU_SG_REL_ ""RelationString"" STRING;",
                    parsers,
                    builderMock.Object,
                    nextLineProviderMock.Object),
                Is.True);
        }


        [Test]
        public void EnumRelationDefinitionCustomPropertyIsParsedTest()
        {
            var builderMock = m_repository.Create<IDbcBuilder>();
            var nextLineProviderMock = m_repository.Create<INextLineProvider>();

            builderMock
                .Setup(x => x.AddRelationCustomProperty(
                    It.IsAny<RelationObjectType>(),
                    It.IsAny<CustomPropertyDefinition>()))
                .Callback<RelationObjectType, CustomPropertyDefinition>((relationType, property) =>
                {
                    Assert.Multiple(() =>
                    {
                        Assert.That(relationType, Is.EqualTo(RelationObjectType.NodeSignal));
                        Assert.That(property.Name, Is.EqualTo("RelationEnum"));
                        Assert.That(property.DataType, Is.EqualTo(CustomPropertyDataType.Enum));

                        Assert.That(property.EnumCustomProperty.Values.Length, Is.EqualTo(3));
                        Assert.That(property.EnumCustomProperty.Values[0], Is.EqualTo("A"));
                        Assert.That(property.EnumCustomProperty.Values[1], Is.EqualTo("B"));
                        Assert.That(property.EnumCustomProperty.Values[2], Is.EqualTo("C"));
                    });
                });


            var parsers = CreateParser();


            Assert.That(
                ParseLine(
                    @"BA_DEF_REL_ BU_SG_REL_ ""RelationEnum"" ENUM ""A"",""B"",""C"";",
                    parsers,
                    builderMock.Object,
                    nextLineProviderMock.Object),
                Is.True);
        }


        [Test]
        public void InvalidRelationDefinitionReturnsSyntaxErrorTest()
        {
            var observer = new Mock<IParseFailureObserver>();

            observer
                .Setup(x => x.PropertyDefinitionSyntaxError());


            var parser = new PropertiesRelationDefinitionLineParser(observer.Object);


            var builderMock = m_repository.Create<IDbcBuilder>();
            var nextLineProviderMock = m_repository.Create<INextLineProvider>();


            Assert.That(
                parser.TryParse(
                    @"BA_DEF_REL_ UNKNOWN ""Invalid"" INT 0 10;",
                    builderMock.Object,
                    nextLineProviderMock.Object),
                Is.True);


            observer.Verify(
                x => x.PropertyDefinitionSyntaxError(),
                Times.Once);
        }
    }
}