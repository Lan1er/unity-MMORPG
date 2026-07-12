using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;


public class UIGuildItem :ListView.ListViewItem
{
    public Text ID;
    public Text nickname;
    public Text memberNumber;
    public Text leader;

    public Image background;
    public Sprite normalBg;
    public Sprite selectedBg;

    public override void onSelected(bool selected)
    {
        this.background.enabled = selected ? true : false;
    }

    public NGuildInfo Info;

    public void SetGuildInfo(NGuildInfo item)
    {
        this.Info = item;
        if(this.ID != null) this.ID.text = this.Info.Id.ToString();
        if (this.nickname != null) this.nickname.text = this.Info.GuildName;
        if (this.memberNumber != null) this.memberNumber.text = this.Info.memberCount.ToString();
        if (this.leader != null) this.leader.text = this.Info.leaderName;
    }
}

