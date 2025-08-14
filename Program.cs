using System;
using System.Linq;
using Balsam.DataServers;
using Balsam.Examples;
using Balsam.MoneyManagement;
using Balsam.TransactionCosts;

namespace Balsam.Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RunChannelBreakout();
            RunEventStudy();
            RunKeltnerBandBreakout();
            RunRsi2();
            RunTripleMA();
        }

        static void RunChannelBreakout()
        {
            var server = new AsciiBarServer("SampleData") { UseMultipleThreads = false };
            var data = server.LoadAll(); //load all available data into a BarSeriesCollection

            var strat = new ChannelBreakout();
            strat.MoneyManager = new FixedFractional();
            //run a single-threaded backtest looping through each symbol in turn before combining into a portfolio.
            strat.RunSimulation(data);
        }

        static void RunEventStudy()
        {
            var server = new AsciiBarServer("SampleData");
            var data = server.LoadSymbol("TY"); //load just the 10 Year Treasury Note

            var strat = new CPIReleases();
            strat.PrimarySeries = data;
            strat.RunSimulation();
            strat.EventStudyReport();
            strat.Chart(); //display a chart with event markers
        }

        public static void RunKeltnerBandBreakout()
        {
            var server = new AsciiBarServer("SampleData");
            var data = server.LoadAll();

            //Variable dictionaries can be used to pass arbitrary data to strategies, money managers, and optimizers
            VariableDictionary vd = new VariableDictionary();
            vd["TransactionCosts"] = new TickTransactionCosts { Commission = 2.5, Ticks = 1 };

            //The call to Strategy.Run runs a multi-threaded simulation. Before each symbol is run, the TransactionCosts
            //property is set from the variable dictionary. After all simulations are complete, the trades are ordered
            //in time sequence and passed to the MoneyManager as a DataStore, and in-memory database. Finally the portfolio
            //simulation is run and a backtest report is generated.
            var mm = new FixedFractional();
            mm.DataStore = Strategy.Run(typeof(KeltnerBandBreakout), vd, data);
            mm.RunSimulation();
        }

        public static void RunRsi2()
        {
            var server = new AsciiBarServer("SampleData");
            var data = server.LoadSymbol("ES");

            //Instantiate a new Rsi2 strategy and set a wide 3.5 ATR stop.
            var strat = new Rsi2() { StopCoefficient = 3.5 };
            strat.PrimarySeries = data;
            strat.RunSimulation();
            strat.Chart(); //chart the strategy entries and exits. Left click and select a range to zoom in; hit <Esc> to zoom out.
        }

        public static void RunTripleMA()
        {
            //The static `Run` method loads all the sample data and then runs a multi - threaded optimization across the `ShortLength`, `LongLength`, and `TrendLength` parameters(180 iterations in total).It then selects the parameter set that delivers the highest Sortino Ratio and finally runs a backtest using the optimal Sortino parameters.

            //Instantiate an AsciiBarServer as before but this time specify that we want bars of type 'ContinuousBar' which includes an extra field for DeliveryDate
            //this example doesn't use it but ContinuousBars can be used to assess transaction costs for rolls for example when the delivery date changes.
            var server = new AsciiBarServer<ContinuousBar>("SampleData");
            var data = server.LoadAll();

            //run a multi-threaded optimization on the ShortLength, LongLength, and TrendLength properties which were decorated with the [Optimize] attribute.
            var opt = new Optimizer();
            opt.Message += OptimizationLogger.Log;
            opt.Optimize(typeof(TripleMA), null, typeof(FixedFractional), null, data);

            //find the parameter combination with the highest Sortino Ratio
            var optimal = opt.GetResults().OfType<PerformanceStats>().OrderByDescending(x => x.SortinoRatio).First();

            Console.WriteLine($"Optimal Sortino Ratio parameters: {optimal.OptimizationProperties}");

            //instantiate a new TripleMA strategy, set the parameters from the optimal parameter combination determined above and run a simulation
            var strat = new TripleMA();
            strat.SetProperties(optimal.OptimizationProperties);
            strat.MoneyManager = new FixedFractional();
            strat.RunSimulation(data);
        }

    }
}
