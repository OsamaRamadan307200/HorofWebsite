using System.Reflection;
using Newtonsoft.Json;
using WebApplication1.Contracts;
using WebApplication1.Models;
using WebApplication1.SlideType;
using WebApplication1.ViewModel;

namespace WebApplication1.Factory
{
    public class SlideFactory : ISlideFactory
    {
        private static readonly Dictionary<string, Type> _questionTypes =
                                Assembly.GetExecutingAssembly().GetTypes()
                                .Where(t => t.IsSubclassOf(typeof(SlideBase)))
                                .ToDictionary(t => t.Name, t => t);

        public SlideBase DeserializeSlide(string questionType, string jsonData)
        {
            if (_questionTypes.TryGetValue(questionType, out var type))
            {
                return (SlideBase)JsonConvert.DeserializeObject(jsonData, type);
            }
            throw new Exception($"Unknown question type: {questionType}");
        }
    }
}
