using Common;
using GameServer.Entities;
using GameServer.Managers;
using GameServer.Models;
using Network;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Services
{
    class TeamService : Singleton<TeamService>
    {
        public TeamService()
        {
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<TeamInviteRequest>(this.OnTeamInviteRequest);
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<TeamInviteResponse>(this.OnTeamInviteResponse);
            MessageDistributer<NetConnection<NetSession>>.Instance.Subscribe<TeamLeaveRequest>(this.OnTeamLeave);
        }

        public void Init()
        {
            TeamManager.Instance.Init();
        }
        void OnTeamInviteRequest(NetConnection<NetSession> sender, TeamInviteRequest request)
        {
            Character character = sender.Session.Character;
            Log.InfoFormat("OnTeamInviteRequest: : FromId:{0} FromName:{1} ToID:{2} ToName:{3}", request.FromId, request.FromName, request.ToId, request.ToName);


            NetConnection<NetSession> target = SessionManager.Instance.GetSession(request.ToId);
            if(target == null)
            {
                sender.Session.Response.teamInviteRes = new TeamInviteResponse();
                sender.Session.Response.teamInviteRes.Result = Result.Failed;
                sender.Session.Response.teamInviteRes.Errormsg = "好友不在线";
                sender.SendResponse();
                return;
            }
            if(target.Session.Character.Team != null)
            {
                sender.Session.Response.teamInviteRes = new TeamInviteResponse();
                sender.Session.Response.teamInviteRes.Result = Result.Failed;
                sender.Session.Response.teamInviteRes.Errormsg = "对方已有队伍";
                sender.SendResponse();
                return;
            }
            Log.InfoFormat("ForwardTeamInviteRequest: : FromId:{0} FromName:{1} ToID:{2} ToName:{3}", request.FromId, request.FromName, request.ToId, request.ToName);
            target.Session.Response.teamInviteReq = request;
            target.SendResponse();
        }
        void OnTeamInviteResponse(NetConnection<NetSession> sender, TeamInviteResponse response)
        {
            Character character = sender.Session.Character;
            Log.InfoFormat("OnTeamInviteResponse: : Character:{0} Result:{1} FromId:{2} ToID:{3}", character.Id,response.Result,response.Request.FromId,response.Request.ToId);
            sender.Session.Response.teamInviteRes = response;
            if(response.Result == Result.Success)
            {
                var requester = SessionManager.Instance.GetSession(response.Request.FromId);
                if(requester == null)
                {
                    sender.Session.Response.teamInviteRes.Result = Result.Failed;
                    sender.Session.Response.teamInviteRes.Errormsg = "请求者已下线";
                }
                else
                {
                    TeamManager.Instance.AddTeamMember(requester.Session.Character, character);
                    requester.Session.Response.teamInviteRes = response;
                    requester.SendResponse();
                }
            }
            sender.SendResponse();
        }
        void OnTeamLeave(NetConnection<NetSession> sender, TeamLeaveRequest request)
        {
            Character character = sender.Session.Character;
            Log.InfoFormat("OnTeamLeave: Character:{0} TeamID:{1} CharacterId:{2}", character.Id, request.TeamId, request.characterId);

            Team currentTeam = character.Team;
            if (currentTeam == null)
            {
                sender.Session.Response.teamLeave = new TeamLeaveResponse
                {
                    Result = Result.Failed,
                    characterId = request.characterId,
                    Errormsg = "当前不在队伍中"
                };
                sender.SendResponse();
                return;
            }

            sender.Session.Response.teamLeave = new TeamLeaveResponse
            {
                Result = Result.Success,
                characterId = request.characterId
            };
            currentTeam.Leave(character);

            sender.SendResponse();
            if (currentTeam.Members.Count > 0)
            {
                BroadcastTeamUpdate(currentTeam);
            }
        }

        private void BroadcastTeamUpdate(Team team)
        {
            if (team == null || team.Members.Count == 0)
                return;

            foreach (var member in team.Members)
            {
                var session = SessionManager.Instance.GetSession(member.Id);
                if (session == null) continue;
                TeamInfoResponse teamInfo = new TeamInfoResponse
                {
                    Result = Result.Success,
                    Team = new NTeamInfo
                    {
                        Id = team.Id,
                        Leader = team.Leader.Id
                    }
                };
                foreach (var m in team.Members)
                {
                    teamInfo.Team.Members.Add(m.GetBasicInfo());
                }

                session.Session.Response.teamInfo = teamInfo;
                session.SendResponse();
            }
        }
    }
}
