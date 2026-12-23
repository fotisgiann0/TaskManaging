namespace TaskManaging.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void Add_TwoNumbers_ReturnsCorrectResult()
        {
            // Arrange
            int number1 = 5;
            int number2 = 3;

            // Act
            int result = number1 + number2;

            // Assert
            Assert.Equal(8, result);
        }
    }
}