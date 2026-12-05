using Battle;
using Common.Battle;
using Common.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UISkillSlot : MonoBehaviour,IPointerClickHandler
{
    public Image icon;
    public Image overlay;
    public Text cdText;
    Skill skill;

    float overlaySpeed = 0;
    float cdRemain = 0;
    
    void Update()
    {
        if (overlay.fillAmount > 0)
        {
            overlay.fillAmount = this.cdRemain / this.skill.Define.CD;
            this.cdText.text = ((int)Math.Ceiling(this.cdRemain)).ToString();
            this.cdRemain -= Time.deltaTime;
        }
        else
        {
            if(overlay.enabled) overlay.enabled = false;
            if(this.cdText.enabled) this.cdText.enabled = false;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        SkillResult result = this.skill.CanCast();
        switch(result)
        {
            case SkillResult.InvalidTarget:
                MessageBox.Show("技能：" + this.skill.Define.Name + "技能目标无效");
                return;
            case SkillResult.OutOfMP:
                MessageBox.Show("技能：" + this.skill.Define.Name + "魔力不足");
                return;
            case SkillResult.CoolDown:
                MessageBox.Show("技能：" + this.skill.Define.Name + "正在冷却");
                return;
        }

        MessageBox.Show("释放技能：" + this.skill.Define.Name);
        this.SetCD(this.skill.Define.CD);
        this.skill.Cast();
    }

    public void SetCD(float cd)
    {
        if(!overlay.enabled) overlay.enabled = true;
        if(!cdText.enabled) cdText.enabled = true;
        this.cdText.text = ((int)Math.Floor(this.cdRemain)).ToString();
        overlay.fillAmount = 1f;
        overlaySpeed = 1f / cd;
        cdRemain = cd;
    }
    internal void SetSkill(Skill skill)
    {
        this.skill = skill;
        if (this.icon != null) this.icon.overrideSprite = Resloader.Load<Sprite>(this.skill.Define.Icon);
        this.SetCD(this.skill.Define.CD);
    } 
}
