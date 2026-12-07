using Solutions;

namespace AoC.Tests;

public class Day02Tests
{
    private readonly Day02 _day = new();
    
    [Theory]                                                                                                                                                                                                                      
    [InlineData("obbvb", "16")]                                                                                                                                                                                                   
    [InlineData("roygbv", "11")]                                                                                                                                                                                                  
    [InlineData("vbgyor", "30")]                                                                                                                                                                                                  
    [InlineData("vvvvvv", "35")]
    public void Part1_Examples(string input, string expected)                                                                                                                                                                     
    {                                                                                                                                                                                                                             
        Assert.Equal(expected, _day.Part1(input));                                                                                                                                                                                
    }
    
    [Theory]                                                                                                                                                                                                                      
    [InlineData("rybryb", "32")]                                                                                                                                                                                                   
    [InlineData("vrvbvg", "33")]                                                                                                                                                                                                  
    [InlineData("groovyyoyo", "55")]                                                                                                                                                                                                  
    [InlineData("roygbvroygbvroygbv", "103")]
    public void Part2_Examples(string input, string expected)                                                                                                                                                                     
    {                                                                                                                                                                                                                             
        Assert.Equal(expected, _day.Part2(input));                                                                                                                                                                                
    }
}