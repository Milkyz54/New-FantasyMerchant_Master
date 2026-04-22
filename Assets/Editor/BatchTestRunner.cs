using System;
using System.IO;
using System.Xml;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

public static class BatchTestRunner
{
    private static int _runFinished;
    private static bool _runSucceeded;

    public static void RunEditMode()
    {
        Run(TestMode.EditMode, "TestResults-EditMode.xml");
    }

    public static void RunPlayMode()
    {
        Run(TestMode.PlayMode, "TestResults-PlayMode.xml");
    }

    private static void Run(TestMode mode, string fileName)
    {
        _runFinished = 0;
        _runSucceeded = false;

        string projectRoot = Directory.GetCurrentDirectory();
        string outputPath = Path.Combine(projectRoot, fileName);

        var api = ScriptableObject.CreateInstance<TestRunnerApi>();
        api.RegisterCallbacks(new Callback(outputPath, success =>
        {
            _runSucceeded = success;
            _runFinished = 1;
        }));

        var filter = new Filter
        {
            testMode = mode
        };

        api.Execute(new ExecutionSettings(filter));
        EditorApplication.update += WaitForCompletion;
    }

    private static void WaitForCompletion()
    {
        if (_runFinished == 0)
            return;

        EditorApplication.update -= WaitForCompletion;
        EditorApplication.Exit(_runSucceeded ? 0 : 1);
    }

    private class Callback : ICallbacks
    {
        private readonly string _outputPath;
        private readonly Action<bool> _onFinished;
        private bool _hadFailures;

        public Callback(string outputPath, Action<bool> onFinished)
        {
            _outputPath = outputPath;
            _onFinished = onFinished;
        }

        public void RunStarted(ITestAdaptor testsToRun)
        {
            _hadFailures = false;
        }

        public void RunFinished(ITestResultAdaptor result)
        {
            try
            {
                WriteXmlReport(result, _outputPath);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError($"[BatchTestRunner] Failed writing XML report: {ex}");
                _hadFailures = true;
            }

            _onFinished?.Invoke(!_hadFailures && result.FailCount == 0);
        }

        public void TestStarted(ITestAdaptor test)
        {
        }

        public void TestFinished(ITestResultAdaptor result)
        {
            if (result.TestStatus == TestStatus.Failed || result.TestStatus == TestStatus.Inconclusive)
                _hadFailures = true;
        }

        private static void WriteXmlReport(ITestResultAdaptor result, string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? ".");
            var settings = new XmlWriterSettings
            {
                Indent = true,
                OmitXmlDeclaration = false
            };

            using var writer = XmlWriter.Create(path, settings);
            writer.WriteStartDocument();
            writer.WriteStartElement("test-run");
            writer.WriteAttributeString("total", result.PassCount + result.FailCount + result.SkipCount + result.InconclusiveCount + "");
            writer.WriteAttributeString("passed", result.PassCount.ToString());
            writer.WriteAttributeString("failed", result.FailCount.ToString());
            writer.WriteAttributeString("skipped", result.SkipCount.ToString());
            writer.WriteAttributeString("inconclusive", result.InconclusiveCount.ToString());
            writer.WriteAttributeString("duration", result.Duration.ToString("0.000"));
            WriteResultNode(writer, result);
            writer.WriteEndElement();
            writer.WriteEndDocument();
        }

        private static void WriteResultNode(XmlWriter writer, ITestResultAdaptor result)
        {
            writer.WriteStartElement("test-case");
            writer.WriteAttributeString("name", result.Name);
            writer.WriteAttributeString("fullname", result.FullName);
            writer.WriteAttributeString("result", result.TestStatus.ToString());
            writer.WriteAttributeString("duration", result.Duration.ToString("0.000"));

            if (!string.IsNullOrWhiteSpace(result.Message))
                writer.WriteElementString("message", result.Message);
            if (!string.IsNullOrWhiteSpace(result.StackTrace))
                writer.WriteElementString("stack-trace", result.StackTrace);

            foreach (var child in result.Children)
                WriteResultNode(writer, child);

            writer.WriteEndElement();
        }
    }
}
