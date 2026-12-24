// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

using System;
using System.Collections.Generic;
using Depra.SerializeReference.Extensions;
using UnityEngine;

namespace Depra.Sound.FMOD
{
	[Serializable]
	[SerializeReferenceMenuPath("FMOD Audio Mixer")]
	public sealed class FMODAudioMixerDescription : IAudioMixerDescription
	{
		[SerializeField] private List<Channel> _channels = new();

		public IAudioMixer Compile()
		{
			var channels = new Dictionary<AudioChannelId, string[]>(_channels.Count);
			foreach (var channel in _channels)
			{
				var id = new AudioChannelId(channel.Name);
				if (!channels.TryAdd(id, channel.Buses))
				{
					throw new AudioChannelDuplicated(id);
				}
			}

			return new FMODAudioMixer(channels);
		}

		[Serializable]
		private struct Channel
		{
			public string Name;
			[FMODBusPath] public string[] Buses;
		}
	}
}
