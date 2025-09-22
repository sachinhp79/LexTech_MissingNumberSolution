using MissingNumberSolution.Infrastructure.Exceptions;
using MissingNumberSolution.Infrastructure.Parser;

namespace MissingNumberSolution.Tests.Infrastructure
{
    public class MissingNumberSolution_Infrastructure_Tests
    {
        [Fact]
        public async Task InputDataParser_ParseDataAsync_ReturnsItems()
        {
            var parser = new InputDataParser<string>();
            var result = await parser.ParseDataAsync("1, 2;3\n4\t5\r6 7");
            Assert.Equal(new[] { "1", "2", "3", "4", "5", "6", "7" }, result);
        }

        [Fact]
        public async Task InputDataParser_Null_ThrowsDataParsingException()
        {
            var parser = new InputDataParser<string>();
            await Assert.ThrowsAsync<DataParsingException>(async () => await parser.ParseDataAsync(null!));
        }
    }
}
