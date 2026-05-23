using System;
using System.Collections.Generic;
using System.Text;
using PublishSubscribeDemo.Transformers;
using Xunit;

namespace PublishSubscribeDemo.Tests
{
    /// <summary>
    /// Transformer test class to perform unit tests
    /// </summary>
    public class TransformerTests
    {
        /// <summary>
        /// Check and see if the transformed text will be to upper case
        /// </summary>
        [Fact]
        public void Transform_ShouldConvertToUpperCase()
        {
            ///initialise the data transformer
            DataTransformer transformer = new DataTransformer();

            ///transform the text
            string result = transformer.TransformText("hello");

            ///see if it equals after the transformation
            Assert.Equal("HELLO", result);
        }
    }
}
