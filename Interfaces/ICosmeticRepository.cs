using dotnet.Models;
using System.Collections.Generic;
using System.Linq;
namespace dotnet.Interfaces;
    public interface ICosmeticRepository{
         List<Cosmetic> GetAll();

        Cosmetic? Get(int id);

        void Add(Cosmetic cosmetic );

        void Delete(int id);

        void Update( Cosmetic cosmetic);

        int Count { get; }
    }
