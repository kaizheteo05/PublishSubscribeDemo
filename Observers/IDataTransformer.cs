using System;
using System.Collections.Generic;
using System.Text;

namespace PublishSubscribeDemo.Observers
{
    /// <summary>
    /// IDataTransformer to transform text received from user input
    /// </summary>
    internal interface IDataTransformer
    {
        /// <summary>
        /// Transform the input text to upper
        /// </summary>
        /// <param name="input">input string from the user</param>
        /// <returns>input string in upper</returns>
        string TransformText(string input);
    }
 }
