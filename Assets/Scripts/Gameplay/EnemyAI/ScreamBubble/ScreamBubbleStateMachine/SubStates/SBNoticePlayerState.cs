using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SBNoticePlayerState : SBProvokedState
{
    public SBNoticePlayerState(ScreamBubble screamBubble, ScreamBubbleStateMachine screamBubbleStateMachine) : base(screamBubble, screamBubbleStateMachine){

    }
    int timer;
    int timerMax = 30;

    int noticeAnimChoice;
    public override void enter(){
        noticeAnimChoice = Random.Range(0,screamBubble.noticeSounds.Length); //CHOOSE YOUR DESTINY

        //Audio stuff
        screamBubble.bubbleAudio.Stop();
        screamBubble.bubbleAudio.clip = screamBubble.noticeSounds[noticeAnimChoice];
        screamBubble.bubbleAudio.Play();

        //Animation stuff
        PlayAnim("SBNotice" + ((noticeAnimChoice+1).ToString()));
        base.enter();
    }
    public override void Update(){
        timer++;
        if(timer<timerMax*.5){
        screamBubble.rb.AddForce(Vector3.up*5.0f,ForceMode.Force);
        } else {
            screamBubble.rb.linearVelocity = Vector3.zero;
        }
        if(timer >= timerMax){
            screamBubble.stateMachine.changeState(screamBubble.sBChasePlayerState);
        }
        base.Update();
    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
