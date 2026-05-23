using PublishSubscribeDemo.Observers;

namespace PublishSubscribeDemo.Transformers
{
    /// <summary>
    /// Data transformer to transform input text to a different string
    /// </summary>
    internal class DataTransformer : IDataTransformer
    {
        /// <summary>
        /// Transform the input text to upper
        /// </summary>
        /// <param name="input">input string from the user</param>
        /// <returns>input string in upper</returns>
        public string TransformText(string input)
        {
            ///convert the input to upper
            string result = input.ToUpper();

            return result;
        }
    }
}
