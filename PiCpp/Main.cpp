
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
// g++ -O3 -DNDEBUG -flto -std=c++20 ./PiCpp/main.cpp -o Pi

// ref value = 3.141 592 653 589 793 238 462 643
// calulated = 3.141 592 653 589 689

#include <time.h>
#include <iostream>

using namespace::std;

int main(int argc, const char * argv[])
{
	clock_t start = clock();
	
	double iterations = 2147483647;
	double tempPi = 0.0f;
	double t=0;

	for (double i = 0; i < iterations; i++)
	{
		t = (i + 0.5) / iterations;
		tempPi += 4.0 / (1.0 + t * t);
	}
	
	double pi = tempPi / iterations;
	
	auto duration = static_cast<long long>((1000*(clock()-start))/CLOCKS_PER_SEC ) ;
	cout.precision(16);
	cout << "Executed " << iterations << " iterations in " << duration << " milliseconds." << endl;
	cout << "pi=" << pi << endl;
	
	return 0;
}

