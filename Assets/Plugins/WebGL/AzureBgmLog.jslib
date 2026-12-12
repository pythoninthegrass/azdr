mergeInto(LibraryManager.library, {
  $AzureBgmLog: {
    installed: false,
    // Same line shape as AudioLog.Format in C#; the browser sees what C# cannot (autoplay block, decoded length, natural end).
    log: function (event, audio, reason) {
      var url = audio.currentSrc || audio.src || '';
      var path = url.split('?')[0];
      var cue = decodeURIComponent(path.substring(path.lastIndexOf('/') + 1)).replace(/\.[^.]+$/, '').replace(/\s+/g, '_');
      var line = '[audio] kind=music event=' + event + ' cue=' + cue + ' clip=' + path.replace(/^[a-z]+:\/\/[^/]+\//, '').replace(/\s+/g, '_') +
        ' gain=' + Number(audio.volume).toFixed(3).replace(/\.?0+$/, '');
      if (isFinite(audio.duration)) line += ' len=' + audio.duration.toFixed(3);
      if (reason) line += ' reason=' + reason;
      console.log(line);
    },
    watch: function (audio) {
      if (audio.azdrLogged) return;
      audio.azdrLogged = true;
      var nativePlay = audio.play.bind(audio);
      audio.play = function () {
        var promise = nativePlay();
        if (promise && promise.catch) promise.catch(function (error) {
          if (error.name === 'NotAllowedError') AzureBgmLog.log('skip', audio, 'autoplay-blocked');
          else if (error.name !== 'AbortError') AzureBgmLog.log('skip', audio, 'play-failed ' + error.name);
        });
        return promise;
      };
      audio.addEventListener('playing', function () { if (!audio.azdrStarted) { audio.azdrStarted = true; AzureBgmLog.log('start', audio); } });
      audio.addEventListener('ended', function () { AzureBgmLog.log('end', audio); });
      audio.addEventListener('error', function () {
        AzureBgmLog.log('skip', audio, 'load-failed ' + (audio.error ? 'code' + audio.error.code : 'unknown'));
      });
    }
  },
  AzureBgmLogEnable__deps: ['$AzureBgm', '$AzureBgmLog'],
  AzureBgmLogEnable: function () {
    if (AzureBgmLog.installed) return;
    AzureBgmLog.installed = true;
    var resume = AzureBgm.resume;
    AzureBgm.resume = function () {
      if (this.audio) AzureBgmLog.watch(this.audio);
      return resume.apply(this, arguments);
    };
  }
});
