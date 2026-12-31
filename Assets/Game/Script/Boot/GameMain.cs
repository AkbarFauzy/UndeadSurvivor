using System.Collections;
using UnityEngine;
using Agate.MVC.Base;
using Agate.MVC.Core;
using Roguelike.Module.ConfigData;
using Roguelike.Module.Items;
using Roguelike.Module.MapProgress;


namespace Roguelike.Boot
{
    public class GameMain : BaseMain<GameMain>, IMain
    {
        protected override IConnector[] GetConnectors()
        {
            return new IConnector[]{
                new ConfigDataConnector(),
               /* new GameAudioConnector(),
                new ProgressDataConnector()*/
            };
        }

        protected override IController[] GetDependencies()
        {
            return new IController[] {
                /*new InsectsDataController(),*/
             /*   new ProgressDataController(),*/
                new ConfigDataController(),
                new MapProgressController(),
                new ItemStashController(),
               /* new GameAudioController()*/
            };
        }

        protected override IEnumerator StartInit()
        {
            Application.targetFrameRate = 60;
            yield return null;
        }


    }

}

