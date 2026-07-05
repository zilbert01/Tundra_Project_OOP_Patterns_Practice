using Xunit;
using NagyBead; 
using NagyBead;
using System.Collections.Generic;
using System.Reflection;

namespace NagyBeadTest;

public class TundraTeszteles
    {
        private void AddColonyToTundra(Tundra t, Colony c)
        {
            var colField = typeof(Tundra).GetField("colonies", BindingFlags.NonPublic | BindingFlags.Instance);
            var cols = (List<Colony>)colField.GetValue(t);
            cols.Add(c);
            
            if (c is PredatorColony p) t.predatorList.Add(p);
            if (c is PreyColony pr) t.PreyList.Add(pr);
        }

        private void SetStartCount(Tundra t, int count)
        {
            var startCountField = typeof(Tundra).GetField("predatorStartCount", BindingFlags.NonPublic | BindingFlags.Instance);
            startCountField.SetValue(t, count);
        }

        private void SetTurn(Tundra t, int turnVal)
        {
            var turnField = typeof(Tundra).GetField("turn", BindingFlags.NonPublic | BindingFlags.Instance);
            turnField.SetValue(t, turnVal);
        }

        [Fact]
        public void Szimulacio_NullaKolonia()
        {
            Tundra tundra = new Tundra();
            bool result = tundra.conditions();
            Assert.True(result);
        }

        [Fact]
        public void Szimulacio_EgyRagadozoEgyZsakmany()
        {
            Tundra tundra = new Tundra();
            SetStartCount(tundra, 10);
            AddColonyToTundra(tundra, new FoxColony("R", 10, 3, 4, 3));
            AddColonyToTundra(tundra, new LemmingColony("L", 100, 2, 200, 30, 2.0));

            bool result = tundra.conditions();
            Assert.False(result);
        }

        [Fact]
        public void Szimulacio_TobbRagadozoTobbZsakmany()
        {
            Tundra tundra = new Tundra();
            SetStartCount(tundra, 20);
            AddColonyToTundra(tundra, new FoxColony("R", 10, 3, 4, 3));
            AddColonyToTundra(tundra, new OwlColony("B", 10, 3, 4, 2));
            AddColonyToTundra(tundra, new LemmingColony("L", 100, 2, 200, 30, 2.0));
            AddColonyToTundra(tundra, new RabbitColony("N", 50, 2, 100, 20, 1.5));

            bool result = tundra.conditions();
            Assert.False(result);
        }

        [Fact]
        public void Szimulacio_LeallasKihalasEseten()
        {
            Tundra tundra = new Tundra();
            SetStartCount(tundra, 10);
            AddColonyToTundra(tundra, new FoxColony("R", 3, 3, 4, 3));
            AddColonyToTundra(tundra, new OwlColony("B", 2, 3, 4, 2));

            bool result = tundra.conditions();
            Assert.True(result);
        }

        [Fact]
        public void Szimulacio_LeallasTulszaporodasEseten()
        {
            Tundra tundra = new Tundra();
            SetStartCount(tundra, 10);
            AddColonyToTundra(tundra, new FoxColony("R", 20, 3, 4, 3));

            bool result = tundra.conditions();
            Assert.True(result);
        }

        [Fact]
        public void Szimulacio_KihaltFajokKivalogatasa()
        {
            Tundra tundra = new Tundra();
            FoxColony fox = new FoxColony("R", 0, 3, 4, 3);
            OwlColony owl = new OwlColony("B", 10, 3, 4, 2);
            AddColonyToTundra(tundra, fox);
            AddColonyToTundra(tundra, owl);

            Assert.Equal(0, fox.Population);
            Assert.True(owl.Population > 0);
        }

        [Fact]
        public void UjKor_NullaKoloniaFrissitese()
        {
            Tundra tundra = new Tundra();
            int initialTurn = tundra.Turn;
            tundra.newTurn();
            Assert.Equal(initialTurn + 1, tundra.Turn);
        }

        [Fact]
        public void UjKor_EgyetlenKoloniaFrissitese()
        {
            Tundra tundra = new Tundra();
            SetTurn(tundra, 2);
            LemmingColony lemming = new LemmingColony("L", 50, 2, 200, 30, 2.0);
            AddColonyToTundra(tundra, lemming);

            tundra.newTurn();

            Assert.Equal(100, lemming.Population);
        }

        [Fact]
        public void UjKor_TobbKoloniaFrissiteseSorrendben()
        {
            Tundra tundra = new Tundra();
            SetTurn(tundra, 2);
            LemmingColony lemming = new LemmingColony("L", 50, 2, 200, 30, 2.0);
            RabbitColony rabbit = new RabbitColony("N", 40, 2, 100, 20, 1.5);
            AddColonyToTundra(tundra, lemming);
            AddColonyToTundra(tundra, rabbit);

            tundra.newTurn();

            Assert.Equal(100, lemming.Population);
            Assert.Equal(60, rabbit.Population);
        }

        [Fact]
        public void UjKor_ListaElejeEsVegeValtozik()
        {
            Tundra tundra = new Tundra();
            SetTurn(tundra, 2);
            LemmingColony lemming1 = new LemmingColony("L1", 10, 2, 200, 30, 2.0);
            LemmingColony lemming2 = new LemmingColony("L2", 20, 2, 200, 30, 2.0);
            LemmingColony lemming3 = new LemmingColony("L3", 30, 2, 200, 30, 2.0);
            
            AddColonyToTundra(tundra, lemming1);
            AddColonyToTundra(tundra, lemming2);
            AddColonyToTundra(tundra, lemming3);

            tundra.newTurn();

            Assert.Equal(20, lemming1.Population);
            Assert.Equal(60, lemming3.Population);
        }

        [Fact]
        public void UjKor_PopulacioNovekedesEsCsokkenes()
        {
            Tundra tundra = new Tundra();
            SetTurn(tundra, 2);
            LemmingColony norm = new LemmingColony("N", 50, 2, 200, 30, 2.0);
            LemmingColony elvandorlo = new LemmingColony("E", 100, 2, 200, 30, 2.0);
            
            AddColonyToTundra(tundra, norm);
            AddColonyToTundra(tundra, elvandorlo);

            tundra.newTurn();

            Assert.Equal(100, norm.Population);
            Assert.Equal(30, elvandorlo.Population);
        }

        [Fact]
        public void Vadaszat_Bagoly_Lemming()
        {
            OwlColony owl = new OwlColony("B", 10, 3, 4, 2);
            LemmingColony lemming = new LemmingColony("L", 100, 2, 200, 30, 2.0);
            owl.hunt(lemming);
            Assert.Equal(70, lemming.Population);
            Assert.Equal(10, owl.Population);
        }

        [Fact]
        public void Vadaszat_Bagoly_Nyul()
        {
            OwlColony owl = new OwlColony("B", 10, 3, 4, 2);
            RabbitColony rabbit = new RabbitColony("N", 100, 2, 100, 20, 1.5);
            owl.hunt(rabbit);
            Assert.Equal(80, rabbit.Population);
            Assert.Equal(10, owl.Population);
        }

        [Fact]
        public void Vadaszat_Bagoly_Szarvas()
        {
            OwlColony owl = new OwlColony("B", 10, 3, 4, 2);
            DeerColony deer = new DeerColony("S", 100, 4, 200, 40, 1.2);
            owl.hunt(deer);
            Assert.Equal(100, deer.Population);
            Assert.Equal(0, owl.Population);
        }

        [Fact]
        public void Vadaszat_Roka_Lemming()
        {
            FoxColony fox = new FoxColony("R", 10, 3, 4, 3);
            LemmingColony lemming = new LemmingColony("L", 100, 2, 200, 30, 2.0);
            fox.hunt(lemming);
            Assert.Equal(95, lemming.Population);
            Assert.Equal(1, fox.Population);
        }

        [Fact]
        public void Vadaszat_Roka_Nyul()
        {
            FoxColony fox = new FoxColony("R", 10, 3, 4, 3);
            RabbitColony rabbit = new RabbitColony("N", 100, 2, 100, 20, 1.5);
            fox.hunt(rabbit);
            Assert.Equal(65, rabbit.Population);
            Assert.Equal(10, fox.Population);
        }

        [Fact]
        public void Vadaszat_Roka_Szarvas()
        {
            FoxColony fox = new FoxColony("R", 10, 3, 4, 3);
            DeerColony deer = new DeerColony("S", 100, 4, 200, 40, 1.2);
            fox.hunt(deer);
            Assert.Equal(100, deer.Population);
            Assert.Equal(0, fox.Population);
        }

        [Fact]
        public void Vadaszat_Jegesmedve_Lemming()
        {
            IceBearColony bear = new IceBearColony("M", 10, 8, 4, 1);
            LemmingColony lemming = new LemmingColony("L", 100, 2, 200, 30, 2.0);
            bear.hunt(lemming);
            Assert.Equal(98, lemming.Population);
            Assert.Equal(0, bear.Population);
        }

        [Fact]
        public void Vadaszat_Jegesmedve_Nyul()
        {
            IceBearColony bear = new IceBearColony("M", 10, 8, 4, 1);
            RabbitColony rabbit = new RabbitColony("N", 100, 2, 100, 20, 1.5);
            bear.hunt(rabbit);
            Assert.Equal(99, rabbit.Population);
            Assert.Equal(0, bear.Population);
        }

        [Fact]
        public void Vadaszat_Jegesmedve_Szarvas()
        {
            IceBearColony bear = new IceBearColony("M", 10, 8, 4, 1);
            DeerColony deer = new DeerColony("S", 100, 4, 200, 40, 1.2);
            bear.hunt(deer);
            Assert.Equal(75, deer.Population);
            Assert.Equal(10, bear.Population);
        }

        [Fact]
        public void Szaporodas_Elvandorlas_Lemming()
        {
            LemmingColony lemming = new LemmingColony("L", 100, 2, 200, 30, 2.0);
            lemming.reproduce();
            lemming.action(new Tundra());
            Assert.Equal(30, lemming.Population);
        }

        [Fact]
        public void Szaporodas_Elvandorlas_Nyul()
        {
            RabbitColony rabbit = new RabbitColony("N", 70, 2, 100, 20, 1.5);
            rabbit.reproduce();
            rabbit.action(new Tundra());
            Assert.Equal(20, rabbit.Population);
        }

        [Fact]
        public void Szaporodas_Elvandorlas_Szarvas()
        {
            DeerColony deer = new DeerColony("S", 170, 4, 200, 40, 1.2);
            deer.reproduce();
            deer.action(new Tundra());
            Assert.Equal(40, deer.Population);
        }

        [Fact]
        public void Szaporodas_Bagoly()
        {
            OwlColony owl = new OwlColony("B", 8, 3, 4, 2);
            owl.reproduce();
            Assert.Equal(12, owl.Population);
        }

        [Fact]
        public void Szaporodas_Roka()
        {
            FoxColony fox = new FoxColony("R", 8, 3, 4, 3);
            fox.reproduce();
            Assert.Equal(14, fox.Population);
        }

        [Fact]
        public void Szaporodas_Jegesmedve()
        {
            IceBearColony bear = new IceBearColony("M", 8, 8, 4, 1);
            bear.reproduce();
            Assert.Equal(10, bear.Population);
        }
    }