using System;
using System.Collections.Generic;
using System.Drawing;

namespace MiniGameHelper
{
	// Token: 0x02000012 RID: 18
	public sealed class RhythmTracker
	{
		// Token: 0x0600004D RID: 77 RVA: 0x0000599C File Offset: 0x00003B9C
		public void Reset()
		{
			this.tracks.Clear();
			this.Decisions.Clear();
			this.lastFrame = -1.0;
			this.framePeriod = 0.016666666666666666;
			for (int i = 0; i < 3; i++)
			{
				this.blockedUntil[i] = -1.0;
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00005A30 File Offset: 0x00003C30
		public List<int> Step(List<Note> notes, Point[] lanes, int height, double now, double leadMs)
		{
			this.Decisions.Clear();
			if (this.lastFrame >= 0.0 && now > this.lastFrame)
			{
				this.framePeriod = this.framePeriod * 0.7 + Math.Min(0.1, now - this.lastFrame) * 0.3;
			}
			this.lastFrame = now;
			List<int> list = new List<int>();
			HashSet<Track> hashSet = new HashSet<Track>();
			notes.Sort((Note a, Note b) => b.Y.CompareTo(a.Y));
			foreach (Note note in notes)
			{
				Track track = null;
				double num = (double)height * 0.65;
				foreach (Track track2 in this.tracks)
				{
					if (track2.Lane == note.Lane && !hashSet.Contains(track2) && now - track2.LastSeen <= 0.16)
					{
						double num2 = track2.Y + track2.Speed * Math.Min(0.08, now - track2.Time);
						double num3 = Math.Abs(num2 - note.Y);
						if (num3 < num)
						{
							num = num3;
							track = track2;
						}
					}
				}
				if (track == null)
				{
					bool flag = note.Y > (double)lanes[note.Lane].Y + (double)height * 0.07;
					track = new Track
					{
						Id = ++this.nextId,
						Lane = note.Lane,
						Y = note.Y,
						Time = now,
						LastSeen = now,
						Created = now,
						Fired = flag,
						LateBorn = flag,
						OriginY = note.Y,
						MotionY = note.Y,
						MotionTime = now,
						ApproachOrigin = (note.Y <= (double)lanes[note.Lane].Y - (double)height * 0.4)
					};
					this.tracks.Add(track);
				}
				else
				{
					double num4 = now - track.Time;
					if (num4 > 0.002)
					{
						double num5 = (note.Y - track.Y) / num4;
						if (num5 >= 0.0 && num5 < (double)(height * 40))
						{
							track.Speed = ((track.Speed == 0.0) ? num5 : (track.Speed * 0.55 + num5 * 0.45));
						}
					}
					if (note.Y > track.MotionY + 1.0)
					{
						track.MotionY = note.Y;
						track.MotionTime = now;
					}
					track.Y = note.Y;
					track.Time = now;
					track.LastSeen = now;
				}
				hashSet.Add(track);
				track.Seen++;
				track.Red |= note.Red;
				double num6 = (double)lanes[note.Lane].Y;
				double num7 = ((this.framePeriod > 0.022222222222222223) ? Math.Min(0.02, this.framePeriod * 0.5) : 0.0);
				double num8 = note.Y + track.Speed * (leadMs / 1000.0 + num7);
				bool flag2 = track.ApproachOrigin && track.MotionY - track.OriginY >= (double)height * 0.25 && track.Speed > (double)height * 0.1 && now - track.MotionTime < 0.12;
				string text = (track.Red ? "red_blocked" : (track.LateBorn ? "first_seen_late" : (track.Fired ? "already_fired" : ((track.Seen < 2) ? "need_confirmation" : ((!track.ApproachOrigin) ? "unconfirmed_approach" : ((!flag2) ? "need_motion_history" : ((now < this.blockedUntil[note.Lane]) ? "lane_debounce" : ((num8 < num6 - 1.0) ? "approaching" : ((note.Y > num6 + (double)height * 0.18) ? "past_hit_window" : "not_moving")))))))));
				if (!track.Fired && !track.Red && track.Seen >= 2 && flag2 && now >= this.blockedUntil[note.Lane] && num8 >= num6 - 1.0 && note.Y <= num6 + (double)height * 0.18)
				{
					track.Fired = true;
					list.Add(note.Lane);
					text = "press_requested";
					this.blockedUntil[note.Lane] = now + 0.04;
				}
				if (note.Y > num6 + (double)height * 0.2)
				{
					track.Fired = true;
				}
				this.Decisions.Add(new TrackDecision
				{
					Id = track.Id,
					Lane = note.Lane,
					Seen = track.Seen,
					Y = note.Y,
					Line = num6,
					Speed = track.Speed,
					Predicted = num8,
					Score = note.Score,
					Red = track.Red,
					ObservedRed = note.Red,
					Reason = text
				});
			}
			foreach (Track track3 in this.tracks)
			{
				if (now - track3.LastSeen > 0.18)
				{
					this.Decisions.Add(new TrackDecision
					{
						Id = track3.Id,
						Lane = track3.Lane,
						Seen = track3.Seen,
						Y = track3.Y,
						Line = (double)lanes[track3.Lane].Y,
						Speed = track3.Speed,
						Predicted = track3.Y,
						Red = track3.Red,
						Reason = (track3.Red ? "lost_red" : (track3.LateBorn ? "lost_late" : (track3.Fired ? "lost_after_press" : "lost_unpressed")))
					});
				}
			}
			this.tracks.RemoveAll((Track t) => now - t.LastSeen > 0.18);
			return list;
		}

		// Token: 0x04000072 RID: 114
		private readonly List<Track> tracks = new List<Track>();

		// Token: 0x04000073 RID: 115
		private readonly double[] blockedUntil = new double[] { -1.0, -1.0, -1.0 };

		// Token: 0x04000074 RID: 116
		private int nextId;

		// Token: 0x04000075 RID: 117
		public readonly List<TrackDecision> Decisions = new List<TrackDecision>();

		// Token: 0x04000076 RID: 118
		private double lastFrame = -1.0;

		// Token: 0x04000077 RID: 119
		private double framePeriod = 0.016666666666666666;
	}
}
