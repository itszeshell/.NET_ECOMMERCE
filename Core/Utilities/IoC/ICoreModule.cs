using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.IoC
{
    public interface ICoreModule
    {
        void Load(IServiceCollection serviceCollection); //.Net servislerini projeye ve bizim ıoc mize(Autofac)  artı olarak ekleyip load edicek bu
    }
}
