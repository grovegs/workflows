using Xunit;
namespace Trial.Tests;
public sealed class ATests {
  [Fact] public void B_Called_ReturnsOne( ) { Assert.Equal(1,new A().B( )); }
}
