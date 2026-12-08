using Common.Data;
using Entities;
using Managers;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Battle
{
    public class Skill
    {
        public NSkillInfo Info;
        public Creature Owner;
        public SkillDefine Define;
        public float cd;

        public NDamageInfo Damage { get; private set; }

        private float castTime = 0;

        private float SkillTime;

        public bool IsCasting = false;
        private int hit;

        public float CD
        {
            get { return cd; }
        }
        public Skill(NSkillInfo info,Creature owner)
        {
            this.Info = info;
            this.Owner = owner;
            this.Define = DataManager.Instance.Skills[(int)this.Owner.Define.Class][this.Info.Id];
            this.cd = 0;
        }

        public SkillResult CanCast(Creature target)
        {
            if(this.Define.CastTarget == Common.Battle.TargetType.Target)
            {
                if(target == null || target == this.Owner)
                    return SkillResult.InvalidTarget;

                int distance = (int)Vector3Int.Distance(this.Owner.position, target.position);
                if(distance > this.Define.CastRange)
                    return SkillResult.OutOfRange;
            }
            if(this.Define.CastTarget == Common.Battle.TargetType.Position && BattleManager.Instance.CurrentPosition == null)
            {
                return SkillResult.InvalidTarget;
            }
            if(this.Owner.Attributes.MP < this.Define.MPCost)
            {
                return SkillResult.OutOfMp;
            }
            if(this.cd > 0)
            {
                return SkillResult.CoolDown;
            }
            
            return SkillResult.Ok;
        }
        public void BeginCast(NDamageInfo damage)
        {
            this.IsCasting = true;
            this.castTime = 0;
            this.SkillTime = 0;
            this.cd = this.Define.CD;
            this.Damage = damage;
            this.Owner.PlayAnim(this.Define.SkillAnim);
        }

        public void OnUpdate(float delta)
        {
            if(this.IsCasting)
            {
                this.SkillTime += delta;
                if(this.SkillTime > 0.5f && this.hit == 0)
                {
                    this.DoHit();
                }
                if(this.SkillTime >= this.Define.CD)
                {
                    this.SkillTime = 0;
                }
            }
            UpdateCD(delta);
        }

        private void DoHit()
        {
            if(this.Damage != null)
            {
                var cha = CharacterManager.Instance.GetCharacter(this.Damage.entityId);
                cha.DoDamage(this.Damage);
            }
            this.hit++;
        }

        private void UpdateCD(float delta)
        {
            if(this.cd > 0)
            {
                this.cd -= delta;
            }
            if(cd < 0) 
                this.cd = 0;
        }
    }
}
