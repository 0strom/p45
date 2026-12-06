using System;

namespace ComputerBootFacade
{
    //Video card
    public class Gpu
    {
        private readonly Random _rng = new Random();

        public void Start()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("GPU: start WORK");
            }
            else
            {
                Console.WriteLine("GPU: start FAIL");
            }
        }

        public void CheckMonitor()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("GPU: check connection WORK");
            }
            else
            {
                Console.WriteLine("GPU: check connection FAIL");
            }
        }

        public void ShowRamData()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("GPU: showing RAM data WORK");
            }
            else
            {
                Console.WriteLine("GPU: showing RAM data FAIL");
            }
        }

        public void ShowCdData()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("GPU: showing CD drive info WORK");
            }
            else
            {
                Console.WriteLine("GPU: showing CD drive info FAIL");
            }
        }

        public void ShowHddData()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("GPU: showing HDD data WORK");
            }
            else
            {
                Console.WriteLine("GPU: showing HDD data FAIL");
            }
        }

        public void ShowGoodbyeMessage()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("GPU: show goodbye message WORK");
            }
            else
            {
                Console.WriteLine("GPU: show goodbye message FAIL");
            }
        }
    }


    //Memory
    public class Ram
    {
        private readonly Random _rng = new Random();

        public void StartDevices()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("RAM: start devices WORK");
            }
            else
            {
                Console.WriteLine("RAM: start devices FAIL");
            }
        }

        public void AnalyzeMemory()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("RAM: memory analysis WORK");
            }
            else
            {
                Console.WriteLine("RAM: memory analysis FAIL");
            }
        }

        public void ClearMemory()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("RAM: clear memory WORK");
            }
            else
            {
                Console.WriteLine("RAM: clear memory FAIL");
            }
        }
    }


    //Hard drive
    public class Hdd
    {
        private readonly Random _rng = new Random();

        public void SpinUp()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("HDD: spin up WORK");
            }
            else
            {
                Console.WriteLine("HDD: spin up FAIL");
            }
        }

        public void CheckBootSector()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("HDD: check boot sector WORK");
            }
            else
            {
                Console.WriteLine("HDD: check boot sector FAIL");
            }
        }

        public void Stop()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("HDD: stop device WORK");
            }
            else
            {
                Console.WriteLine("HDD: stop device FAIL");
            }
        }
    }


    //Optical disc drive
    public class CdDrive
    {
        private readonly Random _rng = new Random();

        public void Start()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("CD drive: start WORK");
            }
            else
            {
                Console.WriteLine("CD drive: start FAIL");
            }
        }

        public void CheckDisc()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("CD drive: check disc presence WORK");
            }
            else
            {
                Console.WriteLine("CD drive: check disc presence FAIL");
            }
        }

        public void ReturnToHomePosition()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("CD drive: return to home position WORK");
            }
            else
            {
                Console.WriteLine("CD drive: return to home position FAIL");
            }
        }
    }


    //Power Supply
    public class Psu
    {
        private readonly Random _rng = new Random();

        public void PowerOn()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("PSU: power supply WORK");
            }
            else
            {
                Console.WriteLine("PSU: power supply FAIL");
            }
        }

        public void PowerGpu()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("PSU: supply power to GPU WORK");
            }
            else
            {
                Console.WriteLine("PSU: supply power to GPU FAIL");
            }
        }

        public void PowerRam()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("PSU: supply power to RAM WORK");
            }
            else
            {
                Console.WriteLine("PSU: supply power to RAM FAIL");
            }
        }

        public void PowerCD()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("PSU: supply power to disc drive WORK");
            }
            else
            {
                Console.WriteLine("PSU: supply power to disc drive FAIL");
            }
        }

        public void PowerHdd()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("PSU: supply power to HDD WORK");
            }
            else
            {
                Console.WriteLine("PSU: supply power to HDD FAIL");
            }
        }

        public void StopPowerGpu()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("PSU: stop power to GPU WORK");
            }
            else
            {
                Console.WriteLine("PSU: stop power to GPU FAIL");
            }
        }

        public void StopPowerRam()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("PSU: stop power to RAM WORK");
            }
            else
            {
                Console.WriteLine("PSU: stop power to RAM FAIL");
            }
        }

        public void StopPowerCD()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("PSU: stop power to disc drive WORK");
            }
            else
            {
                Console.WriteLine("PSU: stop power to disc drive FAIL");
            }
        }

        public void StopPowerHdd()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("PSU: stop power to HDD WORK");
            }
            else
            {
                Console.WriteLine("PSU: stop power to HDD FAIL");
            }
        }

        public void PowerOff()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("PSU: power off WORK");
            }
            else
            {
                Console.WriteLine("PSU: power off FAIL");
            }
        }

    }




    //Sensors
    public class Sensors
    {
        private readonly Random _rng = new Random();

        public void CheckVoltage()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("Sensors: check voltage WORK");
            }
            else
            {
                Console.WriteLine("Sensors: check voltage FAIL");
            }
        }

        public void CheckPsuTemp()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("Sensors: check PSU temperature WORK");
            }
            else
            {
                Console.WriteLine("Sensors: check PSU temperature FAIL");
            }
        }

        public void CheckGpuTemp()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("Sensors: check GPU temperature WORK");
            }
            else
            {
                Console.WriteLine("Sensors: check GPU temperature FAIL");
            }
        }

        public void CheckRamTemp()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("Sensors: check RAM temperature WORK");
            }
            else
            {
                Console.WriteLine("Sensors: check RAM temperature FAIL");
            }
        }

        public void CheckAllTemps()
        {
            if (_rng.Next(2) == 0)
            {
                Console.WriteLine("Sensors: check all systems temperature WORK");
            }
            else
            {
                Console.WriteLine("Sensors: check all systems temperature FAIL");
            }
        }
    }
    public class ComputerFacade
    {
        private readonly Gpu _gpu;
        private readonly Ram _ram;
        private readonly Hdd _hdd;
        private readonly CdDrive _cdDrive;
        private readonly Psu _psu;
        private readonly Sensors _sensors;


        public ComputerFacade(
            Gpu gpu,
            Ram ram,
            Hdd hdd,
            CdDrive cdDrive,
            Psu psu,
            Sensors sensors)
        {
            _gpu = gpu;
            _ram = ram;
            _hdd = hdd;
            _cdDrive = cdDrive;
            _psu = psu;
            _sensors = sensors;
        }


        public void BeginWork()
        {
            _psu.PowerOn();
            _sensors.CheckVoltage();
            _sensors.CheckPsuTemp();
            _sensors.CheckGpuTemp();
            _psu.PowerGpu();
            _gpu.Start();
            _gpu.CheckMonitor();
            _sensors.CheckRamTemp();
            _psu.PowerRam();
            _ram.StartDevices();
            _ram.AnalyzeMemory();
            _gpu.ShowRamData();
            _psu.PowerCD();
            _cdDrive.Start();
            _cdDrive.CheckDisc();
            _gpu.ShowCdData();
            _psu.PowerHdd();
            _hdd.SpinUp();
            _hdd.CheckBootSector();
            _gpu.ShowHddData();
            _sensors.CheckAllTemps();

        }


        public void StopWork()
        {
            _hdd.Stop();
            _ram.ClearMemory();
            _ram.AnalyzeMemory();
            _gpu.ShowGoodbyeMessage();
            _cdDrive.ReturnToHomePosition();
            _psu.StopPowerGpu();
            _psu.StopPowerRam();
            _psu.StopPowerCD();
            _psu.StopPowerHdd();
            _sensors.CheckVoltage();
            _psu.PowerOff();
            Console.WriteLine("End");
        }
    }

    internal class Program
    {
        private static void Main()
        {
            var computer = new ComputerFacade(
                new Gpu(),
                new Ram(),
                new Hdd(),
                new CdDrive(),
                new Psu(),
                new Sensors()
            );

            computer.BeginWork();
            computer.StopWork();
        }
    }
}
