using Noteix.Core;
namespace Noteix.Core.Tests;
public class WorkspaceTests
{
 [Fact] public void MissingPathIsRejected() => Assert.Throws<FileNotFoundException>(() => Workspace.FromPath(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())));
 [Fact] public void UnicodeFolderIsRecognized()
 {
  var path = Path.Combine(Path.GetTempPath(), "Noteix żółć " + Guid.NewGuid());
  Directory.CreateDirectory(path);
  try { var workspace = Workspace.FromPath(path); Assert.Equal(WorkspaceKind.Folder, workspace.Kind); Assert.Equal(path, workspace.Path); }
  finally { Directory.Delete(path); }
 }
}
