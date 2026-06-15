using Common;
using Network;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Services
{
    internal class HelloWorldService : Singleton<HelloWorldService>
    {
        public void Init()
        {
           
        }

        public void Start()
        {
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<FirstTimeRequest>(this.OnFirstTimeRequest);
        }
        void OnFirstTimeRequest(NetConnection<NetSession> sender,FirstTimeRequest request)
        {
            Log.InfoFormat("OnFirstTimeRequest:Helloworld", request.Helloworld);
        }
        public void Stop()
        {

        }
    }
}
