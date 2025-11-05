using Avalonia.Controls;
using Avalonia.Controls.Templates;
using AvaloniaApplication1.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication1
{
    public class ViewModelLocator: IDataTemplate
    {
        /// <summary>
        /// 反射 viewmodel 对应的view
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public Control? Build(object? data)
        {
           

            if (data is ViewModelBase viewModel)
            {
                // var instance = Activator.CreateInstance(value.ModelType);
                //view 的路径对应的命名空间
                var name = data.GetType().FullName!.Replace("Model", "");

                var type = Type.GetType(name); 
                if (type != null)
                {
                    var view = (Control)Program.ServiceProvider?.GetService(type);
                    return view;// Control)Activator.CreateInstance(type)!;
                }
                return Activator.CreateInstance(type) as Control;
                //var viewType = Assembly.GetExecutingAssembly()
                //    .GetTypes()
                //    .FirstOrDefault(t => t.Name == $"{type}");

                //return viewType?.GetConstructors()
                //    .First()
                //    .Invoke(null) as Control;
            }
            return null;
        }

        public bool Match(object? data) => data is ViewModelBase;
    }
}
