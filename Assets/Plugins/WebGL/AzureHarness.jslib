mergeInto(LibraryManager.library, {
  $AzureHarness: {
    callback: 0,
    result: ''
  },
  AzureHarnessInstall__deps: ['$AzureHarness'],
  AzureHarnessInstall: function (callback) {
    AzureHarness.callback = callback;
    window.azdrHarness = function (json) {
      var text = String(json);
      var size = lengthBytesUTF8(text) + 1;
      var pointer = _malloc(size);
      stringToUTF8(text, pointer, size);
      AzureHarness.result = '';
      var receive = AzureHarness.callback;
      try {
        {{{ makeDynCall('vi', 'receive') }}}(pointer);
      } finally {
        _free(pointer);
      }
      return AzureHarness.result;
    };
    window.azdrHarnessReady = true;
  },
  AzureHarnessSetResult__deps: ['$AzureHarness'],
  AzureHarnessSetResult: function (result) {
    AzureHarness.result = UTF8ToString(result);
  }
});
