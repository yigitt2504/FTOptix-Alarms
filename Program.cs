#region Using directives
using System;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.UI;
using FTOptix.HMIProject;
using FTOptix.NativeUI;
using FTOptix.Retentivity;
using FTOptix.CoreBase;
using FTOptix.Core;
using FTOptix.NetLogic;
using FTOptix.RAEtherNetIP;
using FTOptix.CommunicationDriver;
#endregion

public class RuntimeNetLogic1 : BaseNetLogic
{
    int[] alarmcounts = new int[20];
    public override void Start()
    {
        var alarmCountsNode = Project.Current.GetVariable("Model/alarmcounts");
        alarmcounts[0] = 5;
        alarmcounts[1] = 1;
        alarmcounts[2] = 7;
        alarmcounts[3] = 9;
        alarmcounts[4] = 3;
        alarmcounts[5] = 4;
        alarmcounts[6] = 14;
        alarmcounts[7] = 12;
        alarmcounts[8] = 3;
        alarmcounts[9] = 2;
        alarmcounts[10] = 50;
        alarmcounts[11] = 19;
        alarmcounts[12] = 6;
        alarmcounts[13] = 33;
        alarmcounts[14] = 10;
        alarmcounts[15] = 46;
        alarmcounts[16] = 38;
        alarmcounts[17] = 16;
        alarmcounts[18] = 40;
        alarmcounts[19] = 22;

        alarmCountsNode.Value = alarmcounts;

        Top5();

    }

    private void Top5()
    {
        int n = alarmcounts.Length;

        int[] counts = new int[n];
        int[] idx = new int[n];
        for (int i = 0; i < n; i++)
        {
            counts[i] = alarmcounts[i];
            idx[i] = i;

        }

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                if (counts[j] > counts[i])
                {
                    int temp = counts[i];
                    counts[i] = counts[j];
                    counts[j] = temp;

                    int tempIdx = idx[i];
                    idx[i] = idx[j];
                    idx[j] = tempIdx;

                }
            }
        }
        int[] top5Counts = new int[5];
        int[] top5idx = new int[5];
        for (int i = 0; i < 5; i++)
        {
            top5Counts[i] = counts[i];
            top5idx[i] = idx[i];

        }

        var top5CountsNode = Project.Current.GetVariable("Model/top5Counts");
        var top5IndexesNode = Project.Current.GetVariable("Model/top5Indexes");
        top5CountsNode.Value = top5Counts;
        top5IndexesNode.Value = top5idx;
    }

}
