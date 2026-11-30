using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Free-roam quests that make the online days feel like playing a game, not reading one:
/// Day 1, Mint and ภูมิ show the player around town (four welcome stars at the landmarks);
/// Day 2, a meteor shower drops star shards and ภูมิ races the player for them.
/// Pickups are collected by walking into them. Friends follow and talk in bubbles that don't stop the game.
/// </summary>
public partial class NovaWorldDirector
{
    static readonly Color StarGold = new Color(1f, 0.82f, 0.3f), ShardPink = new Color(1f, 0.5f, 0.85f);

    // ---- Day 1: the town tour ----

    IEnumerator TownTour(Hud hud)
    {
        var stops = new (Vector3 at, string who, string line, string reply)[]
        {
            (new Vector3(10.5f, 0f, 11f), "มิ้นท์", "กังหันนี่จุดถ่ายรูปยอดฮิตเลย", "ภูมิ|ถ่ายรูปกันดิ"),
        };
        var gems = new List<GameObject>();
        foreach (var stop in stops) gems.Add(Gem(stop.at, StarGold, 1.2f, true));

        yield return ui.Say(mintBody, "มิ้นท์", "ทัวร์เมืองกัน! เก็บดาวต้อนรับตรงกังหันสิ ได้เหรียญด้วย");
        bool done = false;
        StartCoroutine(Follow(mintBody, -1f, () => done));
        StartCoroutine(Follow(phumBody, 1f, () => done));
        ui.Chatter(phumBody, "ภูมิ", "ดูแสงสีทองนะ เดินเข้าไปเก็บได้เลย", 0.6f);

        int got = 0;
        hud.SetObjective("เก็บดาวต้อนรับ (0/" + stops.Length + ")");
        while (got < stops.Length)
        {
            for (int i = 0; i < gems.Count; i++)
            {
                if (gems[i] == null || !Near(player.transform, gems[i].transform, 1.5f)) continue;
                var at = gems[i].transform.position;
                Destroy(gems[i]);
                gems[i] = null;
                got++;
                Collected(at, "+50 เหรียญ", StarGold);
                hud.SetObjective("เก็บดาวต้อนรับ (" + got + "/" + stops.Length + ")");
                var stop = stops[i];
                ui.Chatter(stop.who == "มิ้นท์" ? mintBody : phumBody, stop.who, stop.line, 0.3f);
                var reply = stop.reply.Split('|');
                ui.Chatter(reply[0] == "มิ้นท์" ? mintBody : phumBody, reply[0], reply[1], 2.6f);
            }
            yield return null;
        }
        hud.SetObjective(null);
        GameSession.GainFollowers(10, "ทัวร์เมืองครบ");
        yield return new WaitForSeconds(0.6f);
        yield return Juice.Banner("ทัวร์ครบแล้ว", "+50 เหรียญ", "ปลดล็อกจุดเกิดใหม่", new Color(0.85f, 0.6f, 0.1f), 1.3f, true);
        done = true;
        yield return new WaitForSeconds(0.3f);
        FaceFriends();
    }

    // ---- Day 2: the meteor shower race ----

    IEnumerator MeteorRace(Hud hud)
    {
        yield return ui.Say(mintBody, "มิ้นท์", "ดาวตกกำลังจะตก! แข่งกับภูมิดิ ใครเก็บได้เยอะกว่าชนะ");
        yield return ui.Say(phumBody, "ภูมิ", "เอาดิ แพ้เลี้ยงขนมนะ 555");

        var spots = new[]
        {
            new Vector3(-5f, 0f, 3.5f), new Vector3(5f, 0f, 4f), new Vector3(-3.5f, 0f, -7f), new Vector3(6.5f, 0f, -4f),
            new Vector3(-8.5f, 0f, -1.5f), new Vector3(0f, 0f, 8.5f), new Vector3(9f, 0f, 1.5f),
        };
        var shards = new List<GameObject>();
        Sfx.Whoosh();
        for (int i = 0; i < spots.Length; i++)
        {
            shards.Add(Gem(spots[i], ShardPink, 0.9f, true));
            StartCoroutine(Fall(shards[i].transform, i * 0.12f));
        }
        yield return new WaitForSeconds(0.9f);

        int mine = 0, his = 0;
        bool over = false;
        StartCoroutine(Rival(phumBody, shards, () => over, () => { his++; Sfx.Tick(0.4f); }));
        ui.Chatter(mintBody, "มิ้นท์", "เริ่ม!!", 0f);
        hud.SetObjective("เก็บเศษดาวตก  คุณ 0 · ภูมิ 0");
        while (mine + his < spots.Length)
        {
            for (int i = 0; i < shards.Count; i++)
            {
                if (shards[i] == null || !Near(player.transform, shards[i].transform, 1.5f)) continue;
                var at = shards[i].transform.position;
                Destroy(shards[i]);
                shards[i] = null;
                mine++;
                Collected(at, "+1", ShardPink);
                if (mine == 2) ui.Chatter(mintBody, "มิ้นท์", "ไวมาก!!", 0.2f);
                if (mine == his + 2) ui.Chatter(phumBody, "ภูมิ", "เห้ย ขี้โกงป่ะเนี่ย 555", 0.2f);
            }
            hud.SetObjective("เก็บเศษดาวตก  คุณ " + mine + " · ภูมิ " + his);
            yield return null;
        }
        over = true;
        hud.SetObjective(null);
        yield return new WaitForSeconds(0.5f);
        if (mine > his)
        {
            GameSession.GainFollowers(20, "ชนะแข่งเก็บดาวตก");
            yield return Juice.Banner("ชนะ!", "คุณ " + mine + " : " + his + " ภูมิ", "ภูมิติดขนมคุณหนึ่งมื้อ", new Color(0.75f, 0.3f, 0.65f), 1.3f, true);
            ui.Chatter(phumBody, "ภูมิ", "พรุ่งนี้แก้มือ!", 0.2f);
        }
        else
        {
            GameSession.GainFollowers(8, "แข่งเก็บดาวตก");
            yield return Juice.Banner("ภูมิชนะ", "คุณ " + mine + " : " + his + " ภูมิ", "เกือบแล้ว กด Shift วิ่งได้นะ", new Color(0.4f, 0.4f, 0.5f), 1.3f, false);
            ui.Chatter(phumBody, "ภูมิ", "ขนมนะ อย่าลืม 555", 0.2f);
        }
        FaceFriends();
        yield return new WaitForSeconds(1.2f);
    }

    /// <summary>ภูมิ heads for the nearest shard left, at a pace a walking player can beat by running.</summary>
    IEnumerator Rival(Transform who, List<GameObject> shards, Func<bool> over, Action scored)
    {
        var animator = who.GetComponentInChildren<Animator>();
        const float speed = 3.1f;
        yield return new WaitForSeconds(0.5f);
        while (!over())
        {
            GameObject goal = null;
            float best = float.MaxValue;
            foreach (var s in shards)
            {
                if (s == null) continue;
                float d = (s.transform.position - who.position).WithY(0f).sqrMagnitude;
                if (d < best) { best = d; goal = s; }
            }
            if (goal == null) break;
            var step = (goal.transform.position - who.position).WithY(0f);
            if (step.magnitude < 0.6f)
            {
                shards[shards.IndexOf(goal)] = null;
                Destroy(goal);
                scored();
                continue;
            }
            who.rotation = Quaternion.RotateTowards(who.rotation, Quaternion.LookRotation(step), 540f * Time.deltaTime);
            who.position = Vector3.MoveTowards(who.position, who.position + step, speed * Time.deltaTime);
            if (animator != null) animator.SetFloat(SpeedId, 1.6f, 0.1f, Time.deltaTime);
            yield return null;
        }
        if (animator != null) animator.SetFloat(SpeedId, 0f);
    }

    static IEnumerator Fall(Transform shard, float delay)
    {
        var spin = shard.GetComponent<Spin>();
        if (spin != null) spin.enabled = false;
        var rest = shard.position;
        shard.position = rest + Vector3.up * 14f;
        yield return new WaitForSeconds(delay);
        for (float t = 0f; t < 0.55f && shard != null; t += Time.deltaTime)
        {
            shard.position = Vector3.Lerp(rest + Vector3.up * 14f, rest, (t / 0.55f) * (t / 0.55f));
            yield return null;
        }
        if (shard == null) yield break;
        shard.position = rest;
        Sfx.Thud(0.25f);
        if (spin != null) spin.enabled = true;
    }

    // ---- Shared ----

    /// <summary>A friend trails a step behind the player (to one side) until <paramref name="stop"/> says so.</summary>
    IEnumerator Follow(Transform who, float sideOffset, Func<bool> stop)
    {
        var animator = who.GetComponentInChildren<Animator>();
        while (!stop())
        {
            var p = player.transform;
            var target = p.position - p.forward * 1.8f + p.right * (1.3f * sideOffset);
            var step = (target - who.position).WithY(0f);
            float distance = step.magnitude;
            if (distance > 30f) who.position = target.WithY(who.position.y);
            float speed = distance > 5f ? 5.5f : distance > 1f ? 2.8f : 0f;
            if (speed > 0f)
            {
                who.rotation = Quaternion.RotateTowards(who.rotation, Quaternion.LookRotation(step), 540f * Time.deltaTime);
                who.position = Vector3.MoveTowards(who.position, who.position + step, speed * Time.deltaTime);
            }
            else Face(who, p.position);
            if (animator != null) animator.SetFloat(SpeedId, speed / 2.2f, 0.1f, Time.deltaTime);
            yield return null;
        }
        if (animator != null) animator.SetFloat(SpeedId, 0f);
    }

    static bool Near(Transform a, Transform b, float range) => (a.position - b.position).WithY(0f).sqrMagnitude < range * range;

    void Collected(Vector3 at, string text, Color color)
    {
        Sfx.Coin();
        var cam = Camera.main;
        if (cam == null) return;
        var screen = cam.WorldToScreenPoint(at + Vector3.up * 0.8f);
        if (screen.z <= 0f) return;
        var local = Juice.FromScreen(screen);
        Juice.Burst(local, 16, 360f);
        Juice.Pop(text, local, color, 40, 120f, 0.9f);
    }
}
