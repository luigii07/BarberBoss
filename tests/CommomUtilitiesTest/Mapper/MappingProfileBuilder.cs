using BarberBoss.Application.Mapping;
using Moq;

namespace CommomUtilitiesTest.Mapper;

public class MappingProfileBuilder
{
    public static MappingProfile Build()
    {
        var mock = new Mock<MappingProfile>();

        return mock.Object;
    }
}
