## [![](https://raw.githubusercontent.com/BalsamResearch/.github/main//images/BalsamLogo_24x24.png)](https://www.balsamresearch.com) Balsam Demo

This project references the `Balsam.Examples` NuGet package which contains several simple example strategies. The `Program.cs` file contains five static methods that reference these strategies, demonstrating various techniques for loading data, running strategies, optimizing model parameters and displaying charts.

> [!NOTE]
> The example strategies in the `Balsam.Examples` NuGet package can be run by the `Balsam.Backtester` without restriction. Modifying these strategies or creating new ones requires a license key, available seperately under a commerical license. [Contact us](mailto:info@balsamresearch.com) to learn more or to request a trial.
## Sample Data
The 'SampleData' directory contains daily continuous history for eight liquid futures contracts from 1990 through 2019:

- Light Sweet Crude Oil (CL)
- Euro Currency (EC) (spliced with Deutsche Mark prior to 1999)
- E-Mini S&P 500 (ES) (spliced with S&P 500 prior to 2003)
- Gold (GC)
- Japanese Yen (JY)
- Natural Gas (NG)
- Soybeans (S)
- 10-Year Treasury Note (TY)

The csv file format is
- Date (YYYY-MM-DD)
- Open
- High
- Low
- Close (Settlement)
- Total Volume (total volume across all deliveries on that date)
- Total Open Interest (total open interest across all deliveries)
- Unadjusted Close (the closing price on that date without the effects of backadjusting)
- Delivery Date (the contract date in YYYYMM format)
> [!IMPORTANT]
> This sample data is provided for demonstration purposes only. It may contain material errors or ommissions and should be viewed as indicative only. Do *not* rely on it for investment decisions.

## About
The `Balsam.Backtester` is a suite of tools designed for rapid prototyping and testing of systematic trading strategies. It can run simple event studies to quantify market "edges" all the way to full blown multi-currency, multi-timeframe, multi-strategy portfolio simulations. Check out the documentation [here](https://backtester.balsamresearch.com/docs/Introduction).

## Balsam Research, LLC
[Balsam Research](https://www.balsamresearch.com) is an independent consulting firm offering custom solutions for systematic investors. We have extensive experience automating investment processes and running real-time systematic investment programs including fully automated futures trading systems. [Contact](mailto:info@balsamresearch.com) us to learn more.
