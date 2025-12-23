// Copyright (C) 2025 Anthony Ransley
// https://github.com/Software101DotNet
//
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <https://www.gnu.org/licenses/>.

// The benchmark build is compiled with the command line
// dotnet build ./PiCSharp/Pi.csproj --configuration Release

// ref value = 3.141 592 653 589 793 238 462 643
// calulated = 3.141 592 653 589 689

using System.Diagnostics;
using System.Globalization;

namespace PiCSharp;

internal class Program
{
    static void Main(string[] args)
    {
        Stopwatch stopWatch = new Stopwatch();
        stopWatch.Start();

        const int N = int.MaxValue;
        double tempPi = 0.0f;
        long i;

        for (i = 0; i < N; i++)
        {
            double t = (double)((i + 0.5) / N);
            tempPi += 4.0 / (1.0 + t * t);
        }

        double pi = tempPi / N;

        stopWatch.Stop();
        float elapsedTime = stopWatch.ElapsedMilliseconds;

        CultureInfo ci = new CultureInfo("en-au");
        Console.WriteLine("Executed {0} iterations in {1} ms", N.ToString("N0", ci), elapsedTime.ToString("N0", ci));

        Console.WriteLine($"pi={pi}");
    }
}

