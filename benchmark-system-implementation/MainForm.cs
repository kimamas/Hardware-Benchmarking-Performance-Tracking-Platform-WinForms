using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Linq;
using System.Threading;
using System.Diagnostics;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;
using System.Management;
using NvAPIWrapper;
using NvAPIWrapper.GPU;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using System;
using System.Threading;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using OpenTK.Mathematics;
using System.IO;
using System.Text.Json;
namespace benchmark_system_implementation
{
    public partial class MainForm : Form
    {
        private GameWindow _gameWindow;
        private double gamingTest;
        private double shaderTest;
        private double memoryTest;

        private double singleCoreTest;
        private double multiCoreTest;

        private double memorySpeedTest;

        private DateTime created;
        public MainForm()
        {
            InitializeComponent();
        }

        private string PerformGpuBenchmark()
        {
            try
            {
                string gpuTestResult = PerformGpuGamingTest();

                string shaderTestResult = PerformShaderTest();

                string memoryTestResult = PerformMemoryBandwidthTest();

                return $"{gpuTestResult}\n{shaderTestResult}\n{memoryTestResult}";
            }
            catch (Exception ex)
            {
                return $"Error during GPU benchmark: {ex.Message}";
            }
        }
        private string PerformGpuGamingTest()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            const int iterations = 2_000_000;
            double result = 0;

            Parallel.For(0, iterations, i =>
            {
                double x = Math.Sin(i * 0.1);
                double y = Math.Cos(i * 0.1);
                double z = Math.Tan(i * 0.1);
                result += Math.Sqrt(x * x + y * y + z * z);
            });

            stopwatch.Stop();
            gamingTest = stopwatch.ElapsedMilliseconds;
            return $"Gaming Test completed in {stopwatch.ElapsedMilliseconds} ms";
        }
        private string PerformShaderTest()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            const int shaderIterations = 1_000_000;
            double shaderResult = 0;

            Parallel.For(0, shaderIterations, i =>
            {
                double x = Math.Sin(i * 0.05) * Math.Cos(i * 0.1);
                double y = Math.Exp(-Math.Abs(i % 1000) / 500.0);
                shaderResult += (x + y) * Math.Pow(Math.Sin(i), 2);
            });

            stopwatch.Stop();
            shaderTest = stopwatch.ElapsedMilliseconds;
            return $"Shader Test completed in {stopwatch.ElapsedMilliseconds} ms";
        }
        private string PerformMemoryBandwidthTest()
        {
            const int bufferSize = 500_000_000;
            byte[] buffer = new byte[bufferSize];
            Stopwatch stopwatch = Stopwatch.StartNew();


            Parallel.For(0, bufferSize / 10_000, i =>
            {
                var rnd = new Random(i);
                for (int j = 0; j < 10_000; j++)
                {
                    int index = i * 10_000 + rnd.Next(0, 10_000);
                    buffer[index] = (byte)((index * rnd.Next(0, 256)) % 256);
                }
            });

            long checksum = 0;
            Parallel.For(0, bufferSize / 10_000, i =>
            {
                var rnd = new Random(i);
                for (int j = 0; j < 10_000; j++)
                {
                    int index = i * 10_000 + rnd.Next(0, 10_000);
                    checksum += buffer[index] ^ 0xFF;
                }
            });

            stopwatch.Stop();
            memoryTest = stopwatch.ElapsedMilliseconds;
            return $"Memory Bandwidth Test completed in {stopwatch.ElapsedMilliseconds} ms";
        }
        private string PerformRamBenchmark()
        {
            const int arraySize = 100_000_000;
            const int iterations = 20;
            double totalTime = 0;
            var results = new List<double>();

            for (int run = 1; run <= iterations; run++)
            {
                try
                {
                    byte[] memoryTestArray = new byte[arraySize];
                    var stopwatch = Stopwatch.StartNew();

                    for (int i = 0; i < arraySize; i++)
                    {
                        memoryTestArray[i] = (byte)(i % 256);
                    }

                    for (int i = 0; i < arraySize; i++)
                    {
                        var value = memoryTestArray[i];
                    }

                    stopwatch.Stop();
                    results.Add(stopwatch.ElapsedMilliseconds);
                    totalTime += stopwatch.ElapsedMilliseconds;
                }
                catch (Exception ex)
                {
                    return $"Error during RAM benchmark (Run {run}): {ex.Message}";
                }
            }

            double averageTime = totalTime / iterations;
            memorySpeedTest = averageTime;
            return $"Memory-Speed Test: {averageTime} ms \n";
        }

        private double PerformSingleCoreTest()
        {
            const int iterations = 100_000_000;
            double result = 0;
            Stopwatch stopwatch = Stopwatch.StartNew();

            for (int i = 0; i < iterations; i += 2)
            {
                var sin1 = Math.Sin(i);
                var cos1 = Math.Cos(i);

                var sin2 = Math.Sin(i + 1);
                var cos2 = Math.Cos(i + 1);

                result += (sin1 * cos1) + (sin2 * cos2);
            }

            stopwatch.Stop();
            singleCoreTest = stopwatch.ElapsedMilliseconds;
            return stopwatch.ElapsedMilliseconds;
        }
        private double PerformMultiCoreTest()
        {

            const int iterations = 100_000_000;
            int tasks = Environment.ProcessorCount;
            double sharedResult = 0;
            object lockObject = new object();

            Stopwatch stopwatch = Stopwatch.StartNew();

            Parallel.For(0, tasks, core =>
            {
                double localResult = 0;
                int workPerTask = iterations / tasks;

                for (int i = 0; i < workPerTask; i++)
                {
                    localResult += Math.Sin(i + core * workPerTask) * Math.Cos(i + core * workPerTask);
                }

                lock (lockObject)
                {
                    sharedResult += localResult;
                }
            });

            stopwatch.Stop();
            multiCoreTest = stopwatch.ElapsedMilliseconds;
            return stopwatch.ElapsedMilliseconds;
        }
        private void WarmUpCpu()
        {
            for (int i = 0; i < 10_000_000; i++)
            {
                _ = Math.Sin(i) * Math.Cos(i);
            }
        }

        private void btBenchmark_Click(object sender, EventArgs e)
        {
            lblGpuBenchmarkResult.Text = "Running GPU Benchmark...";

            lblGpuBenchmarkResult.Text = PerformGpuBenchmark();



            lblInfoCPUResult.Text = $"Running CPU Benchmark...";
            WarmUpCpu();

            var singleCoreResult = PerformSingleCoreTest();
            var multiCoreResult = PerformMultiCoreTest();
            lblInfoCPUResult.Text = $"Single-Core: {singleCoreResult} ms\n" +
                $"Multi-Core: {multiCoreResult} ms";



            lblRamBenchmarkResult.Text = $"Running RAM Benchmark...";

            lblRamBenchmarkResult.Text = PerformRamBenchmark();

            created = DateTime.Now;
        }
        private string GenerateJsonBenchmarkResult()
        {
            var benchmarkResult = new
            {
                created = created,
                GPU = new
                {
                    gamingTest = gamingTest,
                    shaderTest = shaderTest,
                    memoryTest = memoryTest
                },
                CPU = new
                {
                    singleCoreTest = singleCoreTest,
                    multiCoreTest = multiCoreTest
                },
                RAM = new
                {
                    memorySpeedTest = memorySpeedTest
                }
            };

            return JsonSerializer.Serialize(benchmarkResult, new JsonSerializerOptions { WriteIndented = true });
        }
        private void btSave_Click(object sender, EventArgs e)
        {
            if (gamingTest == 0 && shaderTest == 0 && memorySpeedTest == 0 && singleCoreTest == 0 && multiCoreTest == 0 && memorySpeedTest == 0) { MessageBox.Show("Start Benchmarking first"); return; }
            string jsonData = GenerateJsonBenchmarkResult();

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "JSON Files (*.json)|*.json",
                DefaultExt = "json",
                Title = "Save Benchmark Results"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllText(saveFileDialog.FileName, jsonData);
                    MessageBox.Show("Benchmark results saved successfully as JSON!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving results: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

