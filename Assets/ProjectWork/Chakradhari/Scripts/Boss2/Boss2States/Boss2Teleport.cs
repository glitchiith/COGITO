using UnityEngine;

public class Boss2Teleport : BaseBoss2State
{
    float timer = 0f;
    int currOrderIdx = 0;
    public Boss2Teleport()
    {
        state = Boss2State.Teleport;
    }
    public override void EnterState(Boss2Script bs)
    {
        bs.SetDestination(bs.transform.position);
        base.EnterState(bs);
        AudioManager.instance.PlaySFXAtPosition(
            "Boss2 Special Attack",
            bs.transform.position
        );
        timer = bs.moveTime + 1;
        currOrderIdx = 0;
        // Vector3 target = bs.blinkNodes[bs.order[currOrderIdx]].GetPos();
        // bs.speed = Vector3.Distance(bs.transform.position, target) / bs.moveTime;
        // bs.SetDestination(target);
        // Debug.Log("Entered Teleport");
        // currOrderIdx++;
    }

    public override void UpdateState(Boss2Script bs)
    {
        timer += Time.deltaTime;
        if (timer > bs.moveTime)
        {
            timer = 0;
            if (currOrderIdx == bs.blinkNodes.Length)
            {
                Debug.Log("Changing from teleport");
                bs.ChangeState(bs.chasingState);
                return;
            }
            //Debug.Log("Curridx " + currOrderIdx + " length " + bs.blinkNodes.Length);
            //Debug.Log("currOrderIdx " + currOrderIdx + " bsOrder " + bs.order.Count);
            Vector3 target = bs.blinkNodes[bs.order[currOrderIdx]].GetPos();
            bs.SetSpeed(Vector3.Distance(bs.transform.position, target) / bs.moveTime);
            bs.SetDestination(target);
            if (currOrderIdx > 0)
            {
                bs.blinkNodes[bs.order[currOrderIdx - 1]].SetNormal();
            }
            currOrderIdx++;
        }
        bs.MoveBoss();
        //bs.transform.position = Vector3.Lerp(prevTarget, target, timer / bs.blinkTime);
    }

    public override void ExitState(Boss2Script bs)
    {
        bs.blinkNodes[bs.order[currOrderIdx - 1]].SetNormal();
        currOrderIdx = 0;
        bs.SetSpeed(bs.maxSpeed);
        bs.SetDestination(bs.transform.position);
        bs.lr.enabled = false;
        foreach (BlinkNodeScript node in bs.blinkNodes)
        {
            node.gameObject.SetActive(false);
        }
    }
}
