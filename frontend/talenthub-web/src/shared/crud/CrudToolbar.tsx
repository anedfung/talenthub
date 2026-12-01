import { Button } from "primereact/button";
import { Toolbar } from "primereact/toolbar";

interface CrudToolbarProps {
  onCreate: () => void;
  onRefresh?: () => void;
}

export function CrudToolbar({
  onCreate,
  onRefresh
}: CrudToolbarProps) {
  return (
    <Toolbar
      start={
        <Button
          label="New"
          icon="pi pi-plus"
          onClick={onCreate}
        />
      }
      end={
        onRefresh && (
          <Button
            label="Refresh"
            icon="pi pi-refresh"
            severity="secondary"
            outlined
            onClick={onRefresh}
          />
        )
      }
    />
  );
}